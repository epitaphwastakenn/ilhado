import CABECA_chapeus as H
import CABECA_rosto as R
import CABECA_mochilas as B

flat = dict(hair=1, hat=0)
items = {
    'bone': dict(grupo='Hat', forma=H.cap, cor=('ClothBlue', 'RoofBlue'), escala=0.46, boneco=flat),
    'gorro': dict(grupo='Hat', forma=H.beanie, cor=('ClothNavy', 'BossReserved06'), escala=0.44, boneco=flat),
    'capacete': dict(grupo='Hat', forma=H.helmet, cor=('ClothOlive', 'OliveDark'), escala=0.58, boneco=flat),
    'chapeu_cowboy': dict(grupo='Hat', forma=H.cowboy, cor=('Leather', 'CharLeatherDark'), escala=0.5, boneco=flat, campo=1.05),
    'ushanka': dict(grupo='Hat', forma=H.ushanka, cor=('ClothBrown', 'CharLeatherDark'), escala=0.5, boneco=dict(hair=1, hat=0, flaps=True, ears=False)),
    'capacete_tatico': dict(grupo='Hat', forma=H.tactical, cor=('LeadGray', 'ClothBlack'), escala=0.54, boneco=dict(hair=1, hat=0, flaps=True, ears=False)),
    'touca_ladrao': dict(grupo='Hat', forma=H.burglar, cor=('ClothBlack', 'Soot'), escala=0.46, boneco=flat),
    'capacete_obra': dict(grupo='Hat', forma=H.builder, cor=('MechaYellow', 'BlossomYellowDark'), escala=0.52, boneco=flat),
    'chapeu_palha': dict(grupo='Hat', forma=H.straw, cor=('Hay', 'HayDark'), escala=0.5, boneco=flat, campo=1.1),
    'boina': dict(grupo='Hat', forma=H.beret, cor=('TimberRed', 'TimberRedDark'), escala=0.46, boneco=flat),
    'bandana_cabeca': dict(grupo='Hat', forma=H.headscarf, cor=('AirlinerTeal', 'VerdigrisDark'), escala=0.46, boneco=flat),
    'capacete_moto': dict(grupo='Hat', forma=H.rider, cor=('HullRed', 'TimberRedDark'), escala=0.52, boneco=dict(hair=-1, hat=0, ears=False)),
    'oculos_sol': dict(grupo='Glasses', forma=R.sunglasses, cor=('ClothBlack', 'Black'), escala=0.44, boneco=dict(hair=1)),
    'oculos_aviador': dict(grupo='Glasses', forma=R.aviator, cor=('Leather', 'CharLeatherDark'), escala=0.44, boneco=dict(hair=1)),
    'oculos_taticos': dict(grupo='Glasses', forma=R.ballistic, cor=('LeadGray', 'ClothBlack'), escala=0.46, boneco=dict(hair=1)),
    'oculos_redondos': dict(grupo='Glasses', forma=R.rounds, cor=('ClothBrown', 'CharLeatherDark'), escala=0.44, boneco=dict(hair=1)),
    'bandana': dict(grupo='Mask', forma=R.bandana, cor=('ClothRed', 'TimberRed'), escala=0.5, boneco=dict(hair=1, mask=True)),
    'balaclava': dict(grupo='Mask', forma=R.balaclava, cor=('ClothBlack', 'Soot'), escala=0.46, boneco=dict(hair=-1, ears=False, mask=True)),
    'mascara_ladrao': dict(grupo='Mask', forma=R.domino, cor=('ClothBlack', 'Soot'), escala=0.44, boneco=dict(hair=1)),
    'mascara_solda': dict(grupo='Mask', forma=R.welder, cor=('LeadGray', 'MetalDark'), escala=0.5, boneco=dict(hair=1, mask=True)),
    'mochila_pequena': dict(grupo='Backpack', forma=B.small, cor=('ClothRed', 'TimberRed'), escala=1.0, boneco=dict(hair=1, body=True, wear=[('Straps', 0)])),
    'mochila_militar': dict(grupo='Backpack', forma=B.military, cor=('ClothOlive', 'OliveDark'), escala=1.0, boneco=dict(hair=1, body=True, wear=[('Straps', 2)])),
    'mochila_viagem': dict(grupo='Backpack', forma=B.trek, cor=('ClothOrange', 'JumpOrange'), escala=0.86, boneco=dict(hair=1, body=True, wear=[('Straps', 4)])),
    'mochila_paraquedas': dict(grupo='Backpack', forma=B.parachute, cor=('ClothOlive', 'OliveDark'), escala=1.0, boneco=dict(hair=1, body=True, wear=[('Straps', 6)])),
    'mochila_assalto': dict(grupo='Backpack', forma=B.assault, cor=('LeadGray', 'ClothBlack'), escala=1.0, boneco=dict(hair=1, body=True, wear=[('Straps', 2)])),
    'saco_ladrao': dict(grupo='Backpack', forma=B.loot, cor=('ClothBlack', 'Soot'), escala=0.9, boneco=dict(hair=1, body=True)),
    'mochila_escolar': dict(grupo='Backpack', forma=B.school, cor=('ClothBlue', 'RoofBlue'), escala=1.0, boneco=dict(hair=1, body=True, wear=[('Straps', 0)])),
    'cesto_vime': dict(grupo='Backpack', forma=B.basket, cor=('LogLight', 'WoodDark'), escala=1.0, boneco=dict(hair=1, body=True, wear=[('Straps', 0)])),
    'bolsa_tiracolo': dict(grupo='Backpack', forma=B.satchel, cor=('Leather', 'CharLeatherDark'), escala=1.0, boneco=dict(hair=1, body=True))
}
props = {'bone': 620, 'gorro': 1000, 'cesto_vime': 1700, 'bandana': 1500, 'bandana_cabeca': 1500, 'capacete': 800, 'chapeu_cowboy': 700, 'mochila_viagem': 1300, 'mochila_militar': 1100, 'mochila_pequena': 900, 'oculos_sol': 500, 'oculos_redondos': 500}


def budget(name): return props.get(name, 1300)
