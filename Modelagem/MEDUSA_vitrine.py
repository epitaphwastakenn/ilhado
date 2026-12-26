import json, os, re, sys, time
import gpu
import numpy as np
from gpu_extras.batch import batch_for_shader
from mathutils import Matrix, Vector
from mathutils.geometry import tessellate_polygon

gpu.init()
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
folder = os.path.join(root, 'Assets/Ilhado/ShadersFx')
out = os.path.join(root, 'shots', 'vitrine')
os.makedirs(out, exist_ok=True)


def read(name): return open(os.path.join(folder, name), encoding='utf8').read()


def pieces(text, names):
    found = []
    for name in names:
        start = re.search(r'^[ \t]*(?:half|float|int|void|bool)[234]?\s+' + name + r'\s*\(', text, re.M).start()
        brace = text.index('{', start)
        depth, i = 0, brace
        while True:
            depth += {'{': 1, '}': -1}.get(text[i], 0)
            i += 1
            if depth == 0: break
        found.append(text[start:i])
    return '\n'.join(found)


words = '''
#ifndef float2
#define float2 vec2
#define float3 vec3
#define float4 vec4
#endif
#undef half
#undef half2
#undef half3
#undef half4
#undef saturate
#define half2 vec2
#define half3 vec3
#define half4 vec4
#define half float
#define lerp mix
#define frac fract
#define atan2(a, b) atan(a, b)
#define ddx dFdx
#define ddy dFdy
#define UNITY_BRANCH
'''

stubs = '''
#define saturate(x) clamp(x, 0.0, 1.0)
#define _Time vec4(sceneUbo.v[0].x / 20.0, sceneUbo.v[0].x, sceneUbo.v[0].x * 2.0, sceneUbo.v[0].x * 3.0)
#define _WorldSpaceCameraPos sceneUbo.v[1].xyz
struct Light { vec3 direction; vec3 color; float distanceAttenuation; float shadowAttenuation; };
Light GetMainLight() { Light sun; sun.direction = sceneUbo.v[2].xyz; sun.color = sceneUbo.v[3].xyz; sun.distanceAttenuation = 1.0; sun.shadowAttenuation = 1.0; return sun; }
vec3 SampleSH(vec3 n) { return mix(sceneUbo.v[5].xyz, sceneUbo.v[4].xyz, n.y * 0.5 + 0.5); }
#define _ZBufferParams vec4(0.0)
#define UNITY_MATRIX_I_VP mat4(1.0)
vec2 GetNormalizedScreenSpaceUV(vec4 p) { return vec2(0.0); }
float SampleSceneDepth(vec2 uv) { return 0.0; }
vec3 TransformObjectToWorldDir(vec3 d) { return normalize(d); }
vec3 ComputeWorldSpacePosition(vec2 uv, float raw, mat4 m) { return vec3(0.0); }
float LinearEyeDepth(float raw, vec4 z) { return 1.0; }
float FxFogShare(float eyeDepth) { float x = eyeDepth * sceneUbo.v[6].w; return exp(-x * x); }
vec4 FxFog(vec3 color, float alpha, vec3 glow, float eyeDepth) { float clear = FxFogShare(eyeDepth); return vec4(color * clear + sceneUbo.v[6].xyz * ((1.0 - clear) * alpha) + glow * mix(clear, 1.0, 0.35), alpha); }
'''


def glsl(text):
    text = re.sub(r':\s*SV_\w+|:\s*TEXCOORD\d|:\s*POSITION|:\s*NORMAL|:\s*COLOR\d?', '', text)
    text = text.replace('SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb', 'vTint.rgb')
    text = re.sub(r'\bstatic const\b', 'const', text)
    text = re.sub(r'\[unroll\]|\[loop\]', '', text)
    return text


def shape(text, name):
    body = re.search(r'struct ' + name + r'\s*\{(.*?)\};', text, re.S).group(1)
    return [(kind, field) for kind, field in re.findall(r'(\w+)\s+(\w+)\s*(?::|;)', body)]


sizes = {'float': 'FLOAT', 'half': 'FLOAT', 'float2': 'VEC2', 'float3': 'VEC3', 'float4': 'VEC4', 'half2': 'VEC2', 'half3': 'VEC3', 'half4': 'VEC4'}


class Paint:
    def __init__(self, file):
        text = read(file)
        common = read('FxCommon.hlsl')
        self.file = file
        self.defaults, self.slots, defines = {}, {}, ''
        block = text[text.index('Properties'):text.index('SubShader')]
        for name, kind, value in re.findall(r'(_\w+)\s*\(\s*"[^"]*"\s*,\s*(\w+)[^)]*\)?\s*\)\s*=\s*(\([^)]*\)|[-\d.]+|"\w*")', block):
            if kind == '2D': continue
            numbers = [float(x) for x in re.findall(r'-?\d+\.?\d*', value)]
            slot = len(self.slots)
            self.slots[name] = slot
            self.defaults[name] = (numbers + [0, 0, 0, 0])[:4]
            defines += '#define %s paramUbo.v[%d]%s\n' % (name, slot, '' if len(numbers) == 4 else '.x')
        includes = pieces(common, ['FxHash', 'FxHash3', 'FxNoise', 'FxNoise3', 'FxFractal'])
        for extra in re.findall(r'#include "(\w+\.hlsl)"', text):
            if extra in ('FxCommon.hlsl', 'FxLit.hlsl'): continue
            extra_text = read(extra)
            includes += '\n' + pieces(extra_text, re.findall(r'^(?:half|float|int|void|bool)[234]?\s+(\w+)\s*\(', extra_text, re.M))
        program = text[text.index('HLSLPROGRAM'):text.index('ENDHLSL')]
        functions = [n for n in re.findall(r'^[ \t]+(?:half|float|int|void|bool)[234]?\s+(\w+)\s*\([^;{]*\)[^;{]*\s*\{', program, re.M) if n not in ('Frag', 'Vert')]
        locals_ = pieces(program, functions) if functions else ''
        entry, varyings = shape(program, 'Attributes'), shape(program, 'Varyings')
        vert = program[re.search(r'Varyings Vert\(', program).start():]
        depth, i = 0, vert.index('{')
        while True:
            depth += {'{': 1, '}': -1}.get(vert[i], 0)
            i += 1
            if depth == 0: break
        vert = vert[:i]
        frag = pieces(program, ['Frag'])
        structs = 'struct Attributes {%s};\nstruct Varyings {%s};\n' % (' '.join('%s %s;' % f for f in entry), ' '.join('%s %s;' % f for f in varyings))
        info = gpu.types.GPUShaderCreateInfo()
        info.typedef_source('struct SceneData { vec4 v[16]; };\nstruct ParamData { vec4 v[48]; };\nstruct NodeData { vec4 v[240]; };\n')
        info.uniform_buf(0, 'SceneData', 'sceneUbo')
        info.uniform_buf(1, 'ParamData', 'paramUbo')
        info.uniform_buf(2, 'NodeData', 'nodeUbo')
        info.push_constant('MAT4', 'viewProjection')
        info.push_constant('MAT4', 'model')
        info.vertex_in(0, 'VEC3', 'aPos')
        info.vertex_in(1, 'VEC3', 'aTint')
        info.vertex_in(2, 'VEC4', 'aStrand')
        face = gpu.types.GPUStageInterfaceInfo('face_' + file.split('.')[0].lower())
        face.smooth('VEC3', 'vTint')
        for kind, field in varyings:
            if field != 'positionCS': face.smooth(sizes[kind], 'v_' + field)
        info.vertex_out(face)
        info.fragment_out(0, 'VEC4', 'outColor')
        nodes = '#define _Nodes nodeUbo.v\n'
        world = 'vec3 TransformObjectToWorld(vec3 p) { return (model * vec4(p, 1.0)).xyz; }\nvec4 TransformWorldToHClip(vec3 p) { return viewProjection * vec4(p, 1.0); }\n'
        head = words + stubs + defines + nodes + glsl(includes) + '\n'
        moves = '\n'.join('    v_%s = o.%s;' % (field, field) for kind, field in varyings if field != 'positionCS')
        feed = ' '.join('v.%s = %s;' % (field, {'positionOS': 'vec4(aPos, 1.0)', 'strand': 'aStrand', 'uv': 'vec2(0.0)', 'normalOS': 'vec3(0.0, 1.0, 0.0)'}[field]) for kind, field in entry)
        vertex = '#define dFdx(x) (x)\n#define dFdy(x) (x)\n' + head + world + structs + glsl(locals_) + '\n' + glsl(vert) + '\nvoid main() {\n    Attributes v; %s\n    Varyings o = Vert(v);\n    vTint = aTint;\n%s\n    gl_Position = o.positionCS;\n}\n' % (feed, moves)
        back = '\n'.join('    i.%s = v_%s;' % (field, field) for kind, field in varyings if field != 'positionCS')
        fragment = '#define clip(x) if ((x) < 0.0) discard\n' + head + structs + glsl(locals_) + '\n' + glsl(frag) + '\nvoid main() {\n    Varyings i;\n    i.positionCS = vec4(gl_FragCoord.xyz, 1.0 / gl_FragCoord.w);\n%s\n    outColor = Frag(i);\n}\n' % back
        info.vertex_source(vertex)
        info.fragment_source(fragment)
        self.sources = (vertex, fragment)
        self.shader = gpu.shader.create_from_info(info)

    def values(self, extra):
        data = np.zeros((48, 4), np.float32)
        for name, slot in self.slots.items():
            value = extra.get(name, self.defaults[name])
            value = [value] if isinstance(value, (int, float)) else list(value)
            data[slot, :len(value)] = value
        return data


plain_vertex = 'void main() { vTint = aTint; vWorld = (model * vec4(aPos, 1.0)).xyz; vGlow = aStrand.x; gl_Position = viewProjection * vec4(vWorld, 1.0); }'
plain_fragment = words + stubs + '''
void main()
{
    vec3 view = normalize(_WorldSpaceCameraPos - vWorld);
    vec3 normal = normalize(cross(dFdy(vWorld), dFdx(vWorld)));
    if (dot(normal, view) < 0.0) normal = -normal;
    vec3 light = SampleSH(normal) + sceneUbo.v[3].xyz * saturate(dot(normal, sceneUbo.v[2].xyz));
    for (int k = 0; k < 3; k++)
    {
        vec3 way = sceneUbo.v[7 + k * 2].xyz - vWorld;
        float range = sceneUbo.v[7 + k * 2].w;
        float d2 = dot(way, way);
        float fade = saturate(1.0 - pow(d2 / (range * range), 2.0));
        light += sceneUbo.v[8 + k * 2].xyz * (saturate(dot(normal, way / max(0.01, sqrt(d2)))) * fade * fade / max(0.3, d2));
    }
    vec3 color = vTint * light * 0.96 + vTint * vGlow * 1.6;
    float clear = FxFogShare(1.0 / gl_FragCoord.w);
    outColor = vec4(mix(sceneUbo.v[6].xyz, color, vGlow > 0.5 ? mix(clear, 1.0, 0.2) : clear), 1.0);
}
'''


def plain():
    info = gpu.types.GPUShaderCreateInfo()
    info.typedef_source('struct SceneData { vec4 v[16]; };\n')
    info.uniform_buf(0, 'SceneData', 'sceneUbo')
    info.push_constant('MAT4', 'viewProjection')
    info.push_constant('MAT4', 'model')
    info.vertex_in(0, 'VEC3', 'aPos')
    info.vertex_in(1, 'VEC3', 'aTint')
    info.vertex_in(2, 'VEC4', 'aStrand')
    face = gpu.types.GPUStageInterfaceInfo('face_plain')
    face.smooth('VEC3', 'vTint')
    face.smooth('VEC3', 'vWorld')
    face.smooth('FLOAT', 'vGlow')
    info.vertex_out(face)
    info.fragment_out(0, 'VEC4', 'outColor')
    info.vertex_source(plain_vertex)
    info.fragment_source(plain_fragment)
    return gpu.shader.create_from_info(info)


def linear(value):
    value = np.asarray(value, float) / 255.0
    return np.where(value <= 0.04045, value / 12.92, ((value + 0.055) / 1.055) ** 2.4)


def soup(geo, palette, strand=None):
    corners, tints = [], []
    for face, color in zip(geo.f, geo.c):
        tint = tuple(linear(palette[color]))
        cuts = [(0, k, k + 1) for k in range(1, len(face) - 1)] if len(face) < 5 else tessellate_polygon([[Vector(geo.v[i]) for i in face]])
        for cut in cuts:
            for i in cut:
                corners.append(tuple(geo.v[face[i]]))
                tints.append(tint)
    extra = [strand or (0, 0, 0, 0)] * len(corners)
    return corners, tints, extra


def batch(shader, parts):
    pos, tint, strand = [], [], []
    for a, b, c in parts:
        pos += a
        tint += b
        strand += c
    return batch_for_shader(shader, 'TRIS', {'aPos': pos, 'aTint': tint, 'aStrand': strand})


def camera(eye, focus, fov, aspect):
    eye, focus = Vector(eye), Vector(focus)
    ahead = (focus - eye).normalized()
    side = Vector((0, 1, 0)).cross(ahead).normalized()
    up = ahead.cross(side)
    view = Matrix(((side.x, side.y, side.z, -side.dot(eye)), (up.x, up.y, up.z, -up.dot(eye)), (-ahead.x, -ahead.y, -ahead.z, ahead.dot(eye)), (0, 0, 0, 1)))
    f = 1.0 / np.tan(np.radians(fov) / 2)
    near, far = 0.1, 600.0
    project = Matrix(((f / aspect, 0, 0, 0), (0, f, 0, 0), (0, 0, (far + near) / (near - far), 2 * far * near / (near - far)), (0, 0, -1, 0)))
    return project @ view


moods = {
    'caverna': dict(sky=(0.05, 0.13, 0.16), ground=(0.012, 0.03, 0.045), sun=(0.1, 0.2, 0.24), way=(0.2, 0.9, 0.3), fog=(0.012, 0.045, 0.062), density=0.0125, floor=(46, 56, 74)),
    'noite': dict(sky=(0.018, 0.035, 0.07), ground=(0.006, 0.012, 0.025), sun=(0.03, 0.045, 0.09), way=(0.2, 0.9, 0.3), fog=(0.006, 0.014, 0.03), density=0.012, floor=(46, 56, 74)),
    'dia': dict(sky=(0.42, 0.55, 0.72), ground=(0.2, 0.22, 0.18), sun=(1.5, 1.4, 1.15), way=(0.4, 0.8, 0.45), fog=(0.5, 0.65, 0.8), density=0.004, floor=(96, 148, 74))
}


def ubo(array): return gpu.types.GPUUniformBuf(gpu.types.Buffer('FLOAT', array.size, array.astype(np.float32).ravel()))


class Scene:
    def __init__(self, size=(960, 960)):
        self.size = size
        self.off = gpu.types.GPUOffScreen(size[0], size[1], format='RGBA16F')
        self.solid = plain()
        self.opaque, self.clear = [], []

    def shot(self, name, eye, focus, fov, clock, mood='caverna', lamps=()):
        look = moods[mood]
        data = np.zeros((16, 4), np.float32)
        data[0, 0] = clock
        data[1, :3] = eye
        data[2, :3] = np.array(look['way']) / np.linalg.norm(look['way'])
        data[3, :3], data[4, :3], data[5, :3] = look['sun'], look['sky'], look['ground']
        data[6] = (*look['fog'], look['density'])
        for k, (place, reach, color) in enumerate(lamps[:3]):
            data[7 + k * 2] = (*place, reach)
            data[8 + k * 2, :3] = color
        scene = ubo(data)
        kept = [scene]
        view = camera(eye, focus, fov, self.size[0] / self.size[1])
        with self.off.bind():
            fb = gpu.state.active_framebuffer_get()
            fb.clear(color=(*look['fog'], 1), depth=1.0)
            gpu.state.viewport_set(0, 0, *self.size)
            gpu.state.depth_test_set('LESS_EQUAL')
            gpu.state.depth_mask_set(True)
            gpu.state.blend_set('NONE')
            gpu.state.face_culling_set('NONE')
            self.solid.bind()
            for shape_, matrix in self.opaque:
                self.solid.uniform_float('viewProjection', view)
                self.solid.uniform_float('model', matrix)
                self.solid.uniform_block('sceneUbo', scene)
                shape_.draw(self.solid)
            gpu.state.blend_set('ALPHA_PREMULT')
            for paint, shape_, matrix, values, nodes, cull, write in self.clear:
                gpu.state.depth_mask_set(write)
                gpu.state.face_culling_set(cull)
                paint.shader.bind()
                paint.shader.uniform_float('viewProjection', view)
                paint.shader.uniform_float('model', matrix)
                paint.shader.uniform_block('sceneUbo', scene)
                mine = [ubo(paint.values(values)), ubo(nodes if nodes is not None else np.zeros((240, 4), np.float32))]
                kept += mine
                paint.shader.uniform_block('paramUbo', mine[0])
                paint.shader.uniform_block('nodeUbo', mine[1])
                shape_.draw(paint.shader)
            pixels = fb.read_color(0, 0, self.size[0], self.size[1], 4, 0, 'FLOAT')
        pixels.dimensions = self.size[0] * self.size[1] * 4
        np.save(os.path.join(out, name + '.npy'), np.array(pixels, dtype=np.float32).reshape(self.size[1], self.size[0], 4)[::-1, :, :3].astype(np.float16))
