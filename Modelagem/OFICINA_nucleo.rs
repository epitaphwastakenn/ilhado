use std::collections::{BinaryHeap, HashMap};
use std::sync::atomic::{AtomicUsize, Ordering};

type V = [f64; 3];
fn sub(a: V, b: V) -> V { [a[0] - b[0], a[1] - b[1], a[2] - b[2]] }
fn add(a: V, b: V) -> V { [a[0] + b[0], a[1] + b[1], a[2] + b[2]] }
fn mul(a: V, k: f64) -> V { [a[0] * k, a[1] * k, a[2] * k] }
fn dot(a: V, b: V) -> f64 { a[0] * b[0] + a[1] * b[1] + a[2] * b[2] }
fn cross(a: V, b: V) -> V { [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]] }
fn len(a: V) -> f64 { dot(a, a).sqrt() }

struct No { lo: V, hi: V, a: u32, n: u32 }

pub struct Nucleo { t: Vec<[V; 3]>, g: Vec<i32>, no: Vec<No>, ordem: Vec<u32> }

fn caixa(t: &[V; 3]) -> (V, V) {
    let (mut lo, mut hi) = (t[0], t[0]);
    for p in &t[1..] { for k in 0..3 { lo[k] = lo[k].min(p[k]); hi[k] = hi[k].max(p[k]); } }
    (lo, hi)
}

fn perto_tri(p: V, t: &[V; 3]) -> V {
    let (a, b, c) = (t[0], t[1], t[2]);
    let (ab, ac, ap) = (sub(b, a), sub(c, a), sub(p, a));
    let (d1, d2) = (dot(ab, ap), dot(ac, ap));
    if d1 <= 0.0 && d2 <= 0.0 { return a; }
    let bp = sub(p, b);
    let (d3, d4) = (dot(ab, bp), dot(ac, bp));
    if d3 >= 0.0 && d4 <= d3 { return b; }
    let vc = d1 * d4 - d3 * d2;
    if vc <= 0.0 && d1 >= 0.0 && d3 <= 0.0 { return add(a, mul(ab, d1 / (d1 - d3))); }
    let cp = sub(p, c);
    let (d5, d6) = (dot(ab, cp), dot(ac, cp));
    if d6 >= 0.0 && d5 <= d6 { return c; }
    let vb = d5 * d2 - d1 * d6;
    if vb <= 0.0 && d2 >= 0.0 && d6 <= 0.0 { return add(a, mul(ac, d2 / (d2 - d6))); }
    let va = d3 * d6 - d5 * d4;
    if va <= 0.0 && (d4 - d3) >= 0.0 && (d5 - d6) >= 0.0 { return add(b, mul(sub(c, b), (d4 - d3) / ((d4 - d3) + (d5 - d6)))); }
    let s = 1.0 / (va + vb + vc);
    add(a, add(mul(ab, vb * s), mul(ac, vc * s)))
}

fn segs(p1: V, q1: V, p2: V, q2: V) -> (f64, V) {
    let (d1, d2, r) = (sub(q1, p1), sub(q2, p2), sub(p1, p2));
    let (a, e, f) = (dot(d1, d1), dot(d2, d2), dot(d2, r));
    if a < 1e-14 || e < 1e-14 { return (f64::INFINITY, p1); }
    let (b, c) = (dot(d1, d2), dot(d1, r));
    let den = a * e - b * b;
    let mut s = if den > 1e-12 { ((b * f - c * e) / den).clamp(0.0, 1.0) } else { 0.0 };
    let mut t = (b * s + f) / e;
    if t < 0.0 { t = 0.0; s = (-c / a).clamp(0.0, 1.0); } else if t > 1.0 { t = 1.0; s = ((b - c) / a).clamp(0.0, 1.0); }
    let (x, y) = (add(p1, mul(d1, s)), add(p2, mul(d2, t)));
    (len(sub(x, y)), x)
}

fn bate(o: V, d: V, t: &[V; 3]) -> Option<f64> {
    let (e1, e2) = (sub(t[1], t[0]), sub(t[2], t[0]));
    let p = cross(d, e2);
    let det = dot(e1, p);
    if det.abs() < 1e-14 { return None; }
    let inv = 1.0 / det;
    let s = sub(o, t[0]);
    let u = dot(s, p) * inv;
    if u < -1e-6 || u > 1.000001 { return None; }
    let q = cross(s, e1);
    let v = dot(d, q) * inv;
    if v < -1e-6 || u + v > 1.000001 { return None; }
    let k = dot(e2, q) * inv;
    if k >= 0.0 && k <= 1.0 { Some(k) } else { None }
}

fn tri_tri(a: &[V; 3], b: &[V; 3], tol: f64) -> Option<(f64, V)> {
    let mut melhor = (f64::INFINITY, a[0]);
    for i in 0..3 {
        if let Some(k) = bate(a[i], sub(a[(i + 1) % 3], a[i]), b) { return Some((0.0, add(a[i], mul(sub(a[(i + 1) % 3], a[i]), k)))); }
        if let Some(k) = bate(b[i], sub(b[(i + 1) % 3], b[i]), a) { return Some((0.0, add(b[i], mul(sub(b[(i + 1) % 3], b[i]), k)))); }
    }
    for i in 0..3 {
        let q = perto_tri(a[i], b);
        let d = len(sub(q, a[i]));
        if d < melhor.0 { melhor = (d, a[i]); }
        let q = perto_tri(b[i], a);
        let d = len(sub(q, b[i]));
        if d < melhor.0 { melhor = (d, b[i]); }
        for j in 0..3 {
            let r = segs(a[i], a[(i + 1) % 3], b[j], b[(j + 1) % 3]);
            if r.0 < melhor.0 { melhor = r; }
        }
    }
    if melhor.0 <= tol { Some(melhor) } else { None }
}

impl Nucleo {
    fn novo(t: Vec<[V; 3]>, g: Vec<i32>) -> Nucleo {
        let n = t.len();
        let cx: Vec<(V, V)> = t.iter().map(caixa).collect();
        let mut q = Nucleo { t, g, no: Vec::with_capacity(n), ordem: (0..n as u32).collect() };
        if n > 0 { q.divide(&cx, 0, n); }
        q
    }
    fn divide(&mut self, cx: &[(V, V)], a: usize, b: usize) -> usize {
        let (mut lo, mut hi) = ([f64::INFINITY; 3], [f64::NEG_INFINITY; 3]);
        let (mut cl, mut ch) = (lo, hi);
        for &i in &self.ordem[a..b] {
            let c = &cx[i as usize];
            for k in 0..3 {
                lo[k] = lo[k].min(c.0[k]); hi[k] = hi[k].max(c.1[k]);
                let m = c.0[k] + c.1[k];
                cl[k] = cl[k].min(m); ch[k] = ch[k].max(m);
            }
        }
        let eu = self.no.len();
        self.no.push(No { lo, hi, a: a as u32, n: (b - a) as u32 });
        if b - a <= 4 { return eu; }
        let e = (0..3).max_by(|&i, &j| (ch[i] - cl[i]).partial_cmp(&(ch[j] - cl[j])).unwrap()).unwrap();
        let m = (a + b) / 2;
        self.ordem[a..b].select_nth_unstable_by(m - a, |&i, &j| { let (x, y) = (&cx[i as usize], &cx[j as usize]); (x.0[e] + x.1[e]).partial_cmp(&(y.0[e] + y.1[e])).unwrap().then(i.cmp(&j)) });
        self.divide(cx, a, m);
        let d = self.divide(cx, m, b);
        self.no[eu].n = 0;
        self.no[eu].a = d as u32;
        eu
    }
    fn visita<F: FnMut(usize)>(&self, lo: V, hi: V, mut f: F) {
        if self.no.is_empty() { return; }
        let mut pilha = vec![0usize];
        while let Some(i) = pilha.pop() {
            let no = &self.no[i];
            if (0..3).any(|k| no.lo[k] > hi[k] || no.hi[k] < lo[k]) { continue; }
            if no.n > 0 { for &t in &self.ordem[no.a as usize..(no.a + no.n) as usize] { f(t as usize); } }
            else { pilha.push(no.a as usize); pilha.push(i + 1); }
        }
    }
    fn raio<F: FnMut(usize, f64) -> f64>(&self, o: V, d: V, mut f: F) {
        if self.no.is_empty() { return; }
        let inv = [1.0 / d[0], 1.0 / d[1], 1.0 / d[2]];
        let mut max = 1.0f64;
        let mut pilha = [0usize; 96];
        let mut topo = 1;
        while topo > 0 {
            topo -= 1;
            let i = pilha[topo];
            let no = &self.no[i];
            let (mut a, mut b) = (0.0f64, max);
            for k in 0..3 {
                if d[k].abs() < 1e-12 { if o[k] < no.lo[k] || o[k] > no.hi[k] { a = 1.0; b = 0.0; break; } continue; }
                let (x, y) = ((no.lo[k] - o[k]) * inv[k], (no.hi[k] - o[k]) * inv[k]);
                a = a.max(x.min(y) - 1e-9);
                b = b.min(x.max(y) + 1e-9);
            }
            if a > b { continue; }
            if no.n > 0 {
                for &t in &self.ordem[no.a as usize..(no.a + no.n) as usize] { if let Some(k) = bate(o, d, &self.t[t as usize]) { if k <= max { max = f(t as usize, k); } } }
            } else if topo < 94 { pilha[topo] = no.a as usize; pilha[topo + 1] = i + 1; topo += 2; }
        }
    }
    fn perto(&self, p: V, r: f64, fora: i32) -> (f64, i32) {
        let mut m = (r, -1i32);
        let c = [r, r, r];
        self.visita(sub(p, c), add(p, c), |t| { if self.g[t] != fora { let d = len(sub(perto_tri(p, &self.t[t]), p)); if d < m.0 { m = (d, t as i32); } } });
        m
    }
    fn dentro(&self, p: V, fora: i32) -> bool {
        let mut votos = 0;
        for d in [[0.31, 9.0, 0.17], [9.0, 0.23, 0.41], [-0.37, 0.29, -9.0]] {
            let mut m = (2.0, -1i32);
            self.raio(p, d, |t, k| { if self.g[t] != fora && k < m.0 { m = (k, t as i32); } m.0.min(1.0) });
            if m.1 >= 0 {
                let t = &self.t[m.1 as usize];
                if dot(cross(sub(t[1], t[0]), sub(t[2], t[0])), d) > 0.0 { votos += 1; }
            }
        }
        votos == 3
    }
}

fn paralelo<T: Send, F: Fn(usize) -> T + Sync>(n: usize, f: F) -> Vec<T> {
    let fios = std::thread::available_parallelism().map(|q| q.get()).unwrap_or(4).min(8).max(1);
    let prox = AtomicUsize::new(0);
    let bloco = (n / (fios * 8)).max(1);
    let mut tudo: Vec<(usize, Vec<T>)> = std::thread::scope(|s| {
        let hs: Vec<_> = (0..fios).map(|_| s.spawn(|| {
            let mut meu = vec![];
            loop {
                let a = prox.fetch_add(bloco, Ordering::Relaxed);
                if a >= n { return meu; }
                meu.push((a, (a..(a + bloco).min(n)).map(&f).collect()));
            }
        })).collect();
        hs.into_iter().flat_map(|h| h.join().unwrap()).collect()
    });
    tudo.sort_by_key(|q| q.0);
    tudo.into_iter().flat_map(|q| q.1).collect()
}

unsafe fn fatia<'a, T>(p: *const T, n: usize) -> &'a [T] { if n == 0 { &[] } else { std::slice::from_raw_parts(p, n) } }
unsafe fn fatia_mut<'a, T>(p: *mut T, n: usize) -> &'a mut [T] { if n == 0 { &mut [] } else { std::slice::from_raw_parts_mut(p, n) } }

#[no_mangle]
pub unsafe extern "C" fn cascas(t: *const [V; 3], parte: *const i32, n: usize, longe: i64, sai: *mut i32) -> i32 {
    let (t, parte, sai) = (fatia(t, n), fatia(parte, n), fatia_mut(sai, n));
    let q = |v: V| [(v[0] * 1000.0).round() as i32, (v[1] * 1000.0).round() as i32, (v[2] * 1000.0).round() as i32];
    let mut e: Vec<([i32; 3], [i32; 3], i32, u32)> = Vec::with_capacity(n * 3);
    for i in 0..n { for k in 0..3 { let (a, b) = (q(t[i][k]), q(t[i][(k + 1) % 3])); e.push(if a < b { (a, b, parte[i], i as u32) } else { (b, a, parte[i], i as u32) }); } }
    e.sort_unstable();
    let mut pai: Vec<u32> = (0..n as u32).collect();
    fn acha(p: &mut Vec<u32>, mut i: u32) -> u32 { while p[i as usize] != i { p[i as usize] = p[p[i as usize] as usize]; i = p[i as usize]; } i }
    let mut i = 0;
    while i < e.len() {
        let mut j = i;
        while j < e.len() && (e[j].0, e[j].1, e[j].2) == (e[i].0, e[i].1, e[i].2) { j += 1; }
        let mut k = i;
        while k + 1 < j {
            if (e[k + 1].3 as i64 - e[k].3 as i64) < longe {
                let (a, b) = (acha(&mut pai, e[k].3), acha(&mut pai, e[k + 1].3));
                if a != b { pai[a.max(b) as usize] = a.min(b); }
            }
            k += 2;
        }
        i = j;
    }
    let mut mapa = vec![-1i32; n];
    let mut total = 0;
    for i in 0..n {
        let r = acha(&mut pai, i as u32) as usize;
        if mapa[r] < 0 { mapa[r] = total; total += 1; }
        sai[i] = mapa[r];
    }
    total
}

#[no_mangle]
pub unsafe extern "C" fn cria(t: *const [V; 3], g: *const i32, n: usize) -> *mut Nucleo { Box::into_raw(Box::new(Nucleo::novo(fatia(t, n).to_vec(), fatia(g, n).to_vec()))) }

#[no_mangle]
pub unsafe extern "C" fn solta(q: *mut Nucleo) { drop(Box::from_raw(q)); }

#[no_mangle]
pub unsafe extern "C" fn raios(q: *const Nucleo, p: *const V, d: *const V, fora: *const i32, soTri: i32, n: usize, k: *mut f64, tri: *mut i32) {
    let q = &*q;
    let (p, d, fora) = (fatia(p, n), fatia(d, n), fatia(fora, n));
    let r = paralelo(n, |i| {
        let mut m = (f64::INFINITY, -1i32);
        q.raio(p[i], d[i], |t, x| {
            if (if soTri == 1 { t as i32 } else { q.g[t] }) != fora[i] && x < m.0 && !(soTri == 2 && dot(cross(sub(q.t[t][1], q.t[t][0]), sub(q.t[t][2], q.t[t][0])), d[i]) > 0.0) { m = (x, t as i32); }
            m.0.min(1.0)
        });
        m
    });
    let (k, tri) = (fatia_mut(k, n), fatia_mut(tri, n));
    for (i, m) in r.into_iter().enumerate() { k[i] = m.0; tri[i] = m.1; }
}

#[no_mangle]
pub unsafe extern "C" fn furos(q: *const Nucleo, p: *const V, d: *const V, n: usize, cap: usize, quem: *mut i32, k: *mut f64, tri: *mut i32) -> usize {
    let q = &*q;
    let (p, d) = (fatia(p, n), fatia(d, n));
    let r = paralelo(n, |i| {
        let mut l: Vec<(f64, i32)> = vec![];
        q.raio(p[i], d[i], |t, x| { l.push((x, t as i32)); 1.0 });
        l.sort_by(|a, b| a.partial_cmp(b).unwrap());
        l
    });
    let mut m = 0;
    for (i, l) in r.into_iter().enumerate() { for (x, t) in l { if m < cap { *quem.add(m) = i as i32; *k.add(m) = x; *tri.add(m) = t; } m += 1; } }
    m
}

#[no_mangle]
pub unsafe extern "C" fn perto(q: *const Nucleo, p: *const V, fora: *const i32, r: f64, n: usize, dist: *mut f64, tri: *mut i32) {
    let q = &*q;
    let (p, fora) = (fatia(p, n), fatia(fora, n));
    let s = paralelo(n, |i| q.perto(p[i], r, fora[i]));
    for (i, m) in s.into_iter().enumerate() { *dist.add(i) = if m.1 < 0 { f64::INFINITY } else { m.0 }; *tri.add(i) = m.1; }
}

#[no_mangle]
pub unsafe extern "C" fn dentro(q: *const Nucleo, p: *const V, fora: *const i32, n: usize, sai: *mut u8) {
    let q = &*q;
    let (p, fora) = (fatia(p, n), fatia(fora, n));
    for (i, m) in paralelo(n, |i| q.dentro(p[i], fora[i])).into_iter().enumerate() { *sai.add(i) = m as u8; }
}

#[no_mangle]
pub unsafe extern "C" fn contatos(q: *const Nucleo, grupos: usize, tol: f64, cap: usize, sai: *mut [i32; 2], onde: *mut V, dist: *mut f64) -> usize {
    let q = &*q;
    let mut de: Vec<Vec<u32>> = vec![vec![]; grupos];
    for (i, &g) in q.g.iter().enumerate() { if g >= 0 { de[g as usize].push(i as u32); } }
    let r = paralelo(grupos, |g| {
        let mut ja: HashMap<i32, (f64, V)> = HashMap::new();
        for &i in &de[g] {
            let a = &q.t[i as usize];
            let (lo, hi) = caixa(a);
            let c = [tol, tol, tol];
            q.visita(sub(lo, c), add(hi, c), |j| {
                let h = q.g[j];
                if h <= g as i32 { return; }
                if let Some(v) = ja.get(&h) { if v.0 < 0.002 { return; } }
                if let Some(x) = tri_tri(a, &q.t[j], tol) { let v = ja.entry(h).or_insert(x); if x.0 < v.0 { *v = x; } }
            });
        }
        let mut l: Vec<_> = ja.into_iter().collect();
        l.sort_by_key(|x| x.0);
        l
    });
    let mut m = 0;
    for (g, l) in r.into_iter().enumerate() { for (h, (d, p)) in l { if m < cap { *sai.add(m) = [g as i32, h]; *onde.add(m) = p; *dist.add(m) = d; } m += 1; } }
    m
}

#[derive(PartialEq)]
struct Passo(f64, usize);
impl Eq for Passo {}
impl Ord for Passo { fn cmp(&self, o: &Self) -> std::cmp::Ordering { o.0.partial_cmp(&self.0).unwrap().then(o.1.cmp(&self.1)) } }
impl PartialOrd for Passo { fn partial_cmp(&self, o: &Self) -> Option<std::cmp::Ordering> { Some(self.cmp(o)) } }

fn anda(viz: &Vec<Vec<(usize, f64)>>, a: usize) -> Vec<f64> {
    let mut d = vec![f64::INFINITY; viz.len()];
    let mut h = BinaryHeap::new();
    d[a] = 0.0;
    h.push(Passo(0.0, a));
    while let Some(Passo(x, i)) = h.pop() { if x > d[i] { continue; } for &(j, l) in &viz[i] { if x + l < d[j] { d[j] = x + l; h.push(Passo(x + l, j)); } } }
    d
}

fn vara(q: &Nucleo, g: i32, ts: &[u32], tol: f64) -> Option<[f64; 18]> {
    if ts.len() < 4 || ts.len() > 6000 { return None; }
    let mut ids: HashMap<[i32; 3], usize> = HashMap::new();
    let (mut v, mut viz, mut area): (Vec<V>, Vec<Vec<(usize, f64)>>, f64) = (vec![], vec![], 0.0);
    let (mut lo, mut hi) = ([f64::INFINITY; 3], [f64::NEG_INFINITY; 3]);
    for &i in ts {
        let t = &q.t[i as usize];
        area += len(cross(sub(t[1], t[0]), sub(t[2], t[0]))) / 2.0;
        let mut k = [0; 3];
        for j in 0..3 {
            for e in 0..3 { lo[e] = lo[e].min(t[j][e]); hi[e] = hi[e].max(t[j][e]); }
            let c = [(t[j][0] * 1000.0).round() as i32, (t[j][1] * 1000.0).round() as i32, (t[j][2] * 1000.0).round() as i32];
            k[j] = *ids.entry(c).or_insert_with(|| { v.push(t[j]); viz.push(vec![]); v.len() - 1 });
        }
        for j in 0..3 { let (a, b) = (k[j], k[(j + 1) % 3]); if a != b { let l = len(sub(v[a], v[b])); viz[a].push((b, l)); viz[b].push((a, l)); } }
    }
    let diag = len(sub(hi, lo));
    if diag < 0.25 { return None; }
    let fim = |d: &Vec<f64>| d.iter().enumerate().filter(|x| x.1.is_finite()).max_by(|a, b| a.1.partial_cmp(b.1).unwrap().then(b.0.cmp(&a.0))).unwrap().0;
    let a = fim(&anda(&viz, 0));
    let da = anda(&viz, a);
    let b = fim(&da);
    let comp = da[b];
    let diam = area / comp / std::f64::consts::PI;
    if comp < 0.3 || comp < diam * 5.0 || diam < 0.004 { return None; }
    let db = anda(&viz, b);
    let mut nota = [0.0; 18];
    nota[0] = comp;
    nota[1] = diam;
    let largo = diam * 1.75;
    for (lado, (p, dist)) in [(a, &da), (b, &db)].iter().enumerate() {
        let ponta: Vec<usize> = (0..v.len()).filter(|&i| len(sub(v[i], v[*p])) <= largo).collect();
        let m = mul(ponta.iter().fold([0.0; 3], |s, &i| add(s, v[i])), 1.0 / ponta.len() as f64);
        let fora: Vec<usize> = (0..v.len()).filter(|&i| dist[i].is_finite() && len(sub(v[i], v[*p])) > largo).collect();
        if fora.is_empty() { return None; }
        let menor = fora.iter().map(|&i| dist[i]).fold(f64::INFINITY, f64::min);
        let anel: Vec<usize> = fora.into_iter().filter(|&i| dist[i] < menor + largo).collect();
        let c = mul(anel.iter().fold([0.0; 3], |s, &i| add(s, v[i])), 1.0 / anel.len() as f64);
        let trecho = len(sub(m, c));
        let u = mul(sub(m, c), 1.0 / trecho.max(1e-6));
        let avanco = ponta.iter().map(|&i| dot(sub(v[i], m), u)).fold(0.0, f64::max);
        let m = add(m, mul(u, avanco));
        let mut secao: Vec<V> = ponta.iter().map(|&i| { let w = sub(v[i], m); sub(w, mul(u, dot(w, u))) }).collect();
        secao.truncate(12);
        let k = secao.len();
        for i in 0..k { for j in 0..i { secao.push(mul(add(secao[i], secao[j]), 0.5)); } }
        secao.push([0.0; 3]);
        let mut livre = -1.0;
        let mut quem = -1.0;
        let passo = (diam * 0.5).clamp(0.02, 0.06);
        let mut s = 0.0;
        while s <= trecho.min(1.6) {
            let base = sub(m, mul(u, s));
            let mut achou = false;
            for w in &secao { let r = q.perto(add(base, *w), tol, g); if r.1 >= 0 { achou = true; quem = r.1 as f64; break; } }
            if !achou && q.dentro(sub(base, mul(u, 0.004)), g) { achou = true; }
            if achou { livre = s; break; }
            s += passo;
        }
        if livre < 0.0 { livre = s.min(trecho) + 100.0; }
        let o = 2 + lado * 8;
        for e in 0..3 { nota[o + e] = m[e]; nota[o + 3 + e] = u[e]; }
        nota[o + 6] = livre;
        nota[o + 7] = quem;
    }
    Some(nota)
}

#[no_mangle]
pub unsafe extern "C" fn varas(q: *const Nucleo, grupos: usize, tol: f64, sai: *mut [f64; 18]) {
    let q = &*q;
    let mut de: Vec<Vec<u32>> = vec![vec![]; grupos];
    for (i, &g) in q.g.iter().enumerate() { if g >= 0 { de[g as usize].push(i as u32); } }
    for (i, r) in paralelo(grupos, |g| vara(q, g as i32, &de[g], tol)).into_iter().enumerate() { *sai.add(i) = r.unwrap_or([0.0; 18]); }
}
