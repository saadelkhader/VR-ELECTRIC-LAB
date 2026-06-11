# -*- coding: utf-8 -*-
"""
Génère la présentation PowerPoint du projet "VR Electric Lab — ENSAM".
Lancer :  python generate_presentation.py
Sortie  :  VR_Electric_Lab_ENSAM.pptx
"""
import os
from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE

# ─── Thème (bleu profond + orange) ───────────────────────────────────────────
BLEU      = RGBColor(0x0E, 0x2A, 0x47)   # bleu nuit
BLEU_CLAIR= RGBColor(0x1F, 0x6F, 0xB2)
ORANGE    = RGBColor(0xF2, 0x7C, 0x1E)
BLANC     = RGBColor(0xFF, 0xFF, 0xFF)
GRIS      = RGBColor(0x3A, 0x3A, 0x3A)
GRIS_CLAIR= RGBColor(0xEC, 0xF0, 0xF4)

IMG = os.path.join(os.path.dirname(__file__), "images")

prs = Presentation()
prs.slide_width  = Inches(13.333)   # 16:9
prs.slide_height = Inches(7.5)
SW, SH = prs.slide_width, prs.slide_height
BLANK = prs.slide_layouts[6]


# ─── Helpers ─────────────────────────────────────────────────────────────────
def fond(slide, color=BLANC):
    slide.background.fill.solid()
    slide.background.fill.fore_color.rgb = color

def rect(slide, x, y, w, h, color, line=None):
    s = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, x, y, w, h)
    s.fill.solid(); s.fill.fore_color.rgb = color
    if line is None:
        s.line.fill.background()
    else:
        s.line.color.rgb = line; s.line.width = Pt(1)
    s.shadow.inherit = False
    return s

def texte(slide, x, y, w, h, text, size=18, color=GRIS, bold=False,
          align=PP_ALIGN.LEFT, font="Calibri", anchor=MSO_ANCHOR.TOP):
    tb = slide.shapes.add_textbox(x, y, w, h)
    tf = tb.text_frame; tf.word_wrap = True
    tf.vertical_anchor = anchor
    lines = text.split("\n")
    for i, ln in enumerate(lines):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = align
        r = p.add_run(); r.text = ln
        r.font.size = Pt(size); r.font.bold = bold
        r.font.color.rgb = color; r.font.name = font
    return tb

def puces(slide, x, y, w, h, items, size=18, color=GRIS, gap=6):
    tb = slide.shapes.add_textbox(x, y, w, h)
    tf = tb.text_frame; tf.word_wrap = True
    for i, it in enumerate(items):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.space_after = Pt(gap)
        r = p.add_run(); r.text = "•  " + it
        r.font.size = Pt(size); r.font.color.rgb = color; r.font.name = "Calibri"
    return tb

def bandeau_titre(slide, titre, num=None):
    """Bande supérieure bleue + titre orange souligné."""
    rect(slide, 0, 0, SW, Inches(1.15), BLEU)
    rect(slide, 0, Inches(1.15), SW, Inches(0.06), ORANGE)
    texte(slide, Inches(0.5), Inches(0.18), Inches(11.5), Inches(0.85),
          titre, size=30, color=BLANC, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    if num:
        texte(slide, Inches(12.2), Inches(0.18), Inches(0.9), Inches(0.85),
              num, size=16, color=ORANGE, bold=True, align=PP_ALIGN.RIGHT,
              anchor=MSO_ANCHOR.MIDDLE)

def notes(slide, txt):
    slide.notes_slide.notes_text_frame.text = txt

def image_cadre(slide, path, x, y, w, h, caption=None):
    """Image ajustée dans une zone, avec légende optionnelle."""
    if not os.path.exists(path):
        rect(slide, x, y, w, h, GRIS_CLAIR, line=BLEU_CLAIR)
        texte(slide, x, y, w, h, "[ Image : " + os.path.basename(path) + " ]",
              size=14, color=BLEU_CLAIR, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)
        return
    from PIL import Image
    iw, ih = Image.open(path).size
    ratio = min(w / iw, h / ih)
    nw, nh = int(iw * ratio), int(ih * ratio)
    nx = x + (w - nw) // 2
    ny = y + (h - nh) // 2
    slide.shapes.add_picture(path, nx, ny, nw, nh)
    if caption:
        texte(slide, x, y + h + Inches(0.05), w, Inches(0.35), caption,
              size=12, color=GRIS, align=PP_ALIGN.CENTER)

P = lambda n: os.path.join(IMG, n)


# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 1 — TITRE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s, BLEU)
rect(s, 0, Inches(3.05), SW, Inches(0.08), ORANGE)
texte(s, Inches(0.8), Inches(1.5), Inches(11.7), Inches(1.5),
      "VR ELECTRIC LAB", size=54, color=BLANC, bold=True, align=PP_ALIGN.CENTER)
texte(s, Inches(0.8), Inches(3.2), Inches(11.7), Inches(0.9),
      "Laboratoire d'Électricité Virtuel — ENSAM", size=28, color=ORANGE,
      bold=True, align=PP_ALIGN.CENTER)
texte(s, Inches(0.8), Inches(4.3), Inches(11.7), Inches(0.7),
      "Simulation immersive de circuits électriques en réalité virtuelle",
      size=18, color=GRIS_CLAIR, align=PP_ALIGN.CENTER)
texte(s, Inches(0.8), Inches(5.9), Inches(11.7), Inches(0.6),
      "Saad El Khader  •  Walid El Majdi", size=20, color=BLANC,
      bold=True, align=PP_ALIGN.CENTER)
texte(s, Inches(0.8), Inches(6.5), Inches(11.7), Inches(0.5),
      "Unity 6  |  XR Interaction Toolkit  |  OpenXR  —  Projet 0 €",
      size=13, color=GRIS_CLAIR, align=PP_ALIGN.CENTER)
notes(s, "Bonjour. Nous présentons VR Electric Lab, un laboratoire d'électricité "
         "virtuel développé à l'ENSAM, qui permet aux étudiants d'assembler et de "
         "tester des circuits électriques réels en réalité virtuelle.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 2 — SOMMAIRE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Sommaire", "02")
items = [
    "Contexte", "Problématique", "Notre solution", "Le laboratoire virtuel (démo)",
    "Architecture technique", "Le moteur électrique", "Les composants",
    "Interaction & immersion", "Pédagogie (TP guidés)", "Stack technique",
    "Résultats & avancement", "Perspectives",
]
col1 = items[:6]; col2 = items[6:]
for i, it in enumerate(col1):
    texte(s, Inches(1.2), Inches(1.7 + i*0.75), Inches(5.2), Inches(0.6),
          f"{i+1}.  {it}", size=20, color=BLEU, bold=True)
for i, it in enumerate(col2):
    texte(s, Inches(7.0), Inches(1.7 + i*0.75), Inches(5.2), Inches(0.6),
          f"{i+7}.  {it}", size=20, color=BLEU, bold=True)
notes(s, "Voici le déroulé : nous partons du contexte et du problème, puis notre "
         "solution, une démo du labo, l'architecture et le moteur, l'interaction, "
         "la dimension pédagogique, et enfin les résultats et perspectives.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 3 — CONTEXTE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Contexte", "03")
puces(s, Inches(0.7), Inches(1.7), Inches(6.2), Inches(4.8), [
    "Les travaux pratiques (TP) d'électricité sont essentiels en formation d'ingénieur.",
    "Ils permettent de manipuler batteries, résistances, lampes, multimètres…",
    "L'étudiant apprend par la pratique : loi d'Ohm, circuits série/parallèle.",
    "Mais les salles de TP physiques imposent de fortes contraintes (coût, sécurité, accès).",
    "D'où l'intérêt d'une alternative numérique immersive.",
], size=18, gap=14)
image_cadre(s, P("02_lab_overview.png"), Inches(7.1), Inches(1.9),
            Inches(5.6), Inches(4.0), "Notre salle de TP virtuelle")
notes(s, "Les TP d'électricité sont au cœur de la formation, mais les salles "
         "physiques posent des contraintes fortes — c'est le point de départ.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 4 — PROBLÉMATIQUE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Problématique", "04")
cartes = [
    ("Coût élevé", "Équipement, composants et entretien représentent un budget important."),
    ("Risques de sécurité", "Courts-circuits, composants qui grillent, risque électrique."),
    ("Accès limité", "Postes en nombre réduit, horaires fixes, matériel qui s'use."),
    ("Pas de pratique à distance", "L'apprentissage en ligne manque de manipulation réelle."),
]
for i, (t, d) in enumerate(cartes):
    cx = Inches(0.7 + (i % 2) * 6.1)
    cy = Inches(1.7 + (i // 2) * 2.5)
    rect(s, cx, cy, Inches(5.7), Inches(2.1), GRIS_CLAIR, line=ORANGE)
    texte(s, cx + Inches(0.25), cy + Inches(0.2), Inches(5.2), Inches(0.6),
          t, size=20, color=ORANGE, bold=True)
    texte(s, cx + Inches(0.25), cy + Inches(0.85), Inches(5.2), Inches(1.1),
          d, size=15, color=GRIS)
notes(s, "Quatre problèmes majeurs : le coût, la sécurité, l'accès limité, et "
         "l'absence de pratique réelle à distance. Notre projet répond à ces quatre points.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 5 — NOTRE SOLUTION
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Notre solution", "05")
rect(s, Inches(0.7), Inches(1.6), Inches(11.9), Inches(1.3), BLEU)
texte(s, Inches(1.0), Inches(1.6), Inches(11.3), Inches(1.3),
      "Un laboratoire d'électricité en réalité virtuelle : sûr, gratuit, illimité.\n"
      "L'étudiant assemble de vrais circuits avec ses mains et observe leur comportement en temps réel.",
      size=18, color=BLANC, bold=True, anchor=MSO_ANCHOR.MIDDLE, align=PP_ALIGN.CENTER)
benefices = [
    ("🔒  Zéro risque", "Aucun danger électrique, aucun composant détruit pour de bon."),
    ("💸  Zéro coût", "Aucun matériel à acheter ni à remplacer."),
    ("♾️  Illimité", "Composants à volonté, expériences répétables à l'infini."),
    ("🌍  Accessible", "Utilisable en VR (Meta Quest) comme sur PC, à distance."),
]
for i, (t, d) in enumerate(benefices):
    cx = Inches(0.7 + (i % 2) * 6.1)
    cy = Inches(3.3 + (i // 2) * 1.85)
    rect(s, cx, cy, Inches(5.7), Inches(1.6), GRIS_CLAIR, line=BLEU_CLAIR)
    texte(s, cx + Inches(0.25), cy + Inches(0.15), Inches(5.2), Inches(0.6),
          t, size=18, color=BLEU, bold=True)
    texte(s, cx + Inches(0.25), cy + Inches(0.75), Inches(5.2), Inches(0.7),
          d, size=14, color=GRIS)
notes(s, "Notre solution : un labo virtuel sûr, gratuit et illimité. L'étudiant "
         "manipule de vrais circuits et voit le résultat instantanément.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 6 — DÉMO VISUELLE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Le laboratoire virtuel", "06")
image_cadre(s, P("01_lab_logo_ensam.png"), Inches(0.5), Inches(1.45),
            Inches(7.7), Inches(3.0))
image_cadre(s, P("03_lab_names.png"), Inches(0.5), Inches(4.55),
            Inches(7.7), Inches(2.6))
image_cadre(s, P("04_components_bench.png"), Inches(8.45), Inches(1.45),
            Inches(4.4), Inches(2.7), "Composants sur la paillasse")
texte(s, Inches(8.45), Inches(4.5), Inches(4.4), Inches(2.6),
      "Une salle de TP complète :\n\n"
      "• 6 postes de travail\n"
      "• Paillasse murale + vitrines\n"
      "• Tableau de formules\n"
      "• Équipements de sécurité\n"
      "• Logo « Laboratoire d'Électricité ENSAM »",
      size=15, color=GRIS)
notes(s, "Voici notre laboratoire 3D : une salle réaliste avec postes de travail, "
         "vitrines, tableau de formules, sécurité, et notre identité ENSAM au mur.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 7 — ARCHITECTURE TECHNIQUE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Architecture technique", "07")
texte(s, Inches(0.7), Inches(1.4), Inches(12), Inches(0.5),
      "Architecture événementielle : chaque action déclenche un recalcul propre du circuit.",
      size=16, color=GRIS)
# Flux de blocs
blocs = [
    ("Interaction\n(VR / PC)", BLEU_CLAIR),
    ("EventBus\n(événements)", ORANGE),
    ("CircuitEngine\n(orchestrateur)", BLEU),
    ("CircuitSolver\n(calcul)", BLEU),
    ("Composants\n(lampe, batterie…)", BLEU_CLAIR),
]
bw, bh = Inches(2.15), Inches(1.4)
y = Inches(3.0)
x0 = Inches(0.55)
gap = Inches(0.35)
for i, (t, c) in enumerate(blocs):
    x = Emu(int(x0) + i * (int(bw) + int(gap)))
    rect(s, x, y, bw, bh, c)
    texte(s, x, y, bw, bh, t, size=14, color=BLANC, bold=True,
          align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)
    if i < len(blocs) - 1:
        ax = Emu(int(x) + int(bw) + Emu(int(Inches(0.02))))
        ar = s.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW, ax, Emu(int(y)+int(Inches(0.5))),
                                Inches(0.33), Inches(0.4))
        ar.fill.solid(); ar.fill.fore_color.rgb = ORANGE; ar.line.fill.background()
puces(s, Inches(0.7), Inches(4.9), Inches(12), Inches(2.2), [
    "EventBus : système publish/subscribe central — découple toutes les briques.",
    "CircuitEngine : réagit aux changements, ne calcule jamais dans Update() (performance VR).",
    "CircuitSolver : résout la topologie du circuit et applique la loi d'Ohm.",
    "Chaque composant réagit visuellement au résultat (la lampe s'allume, etc.).",
], size=16, gap=8)
notes(s, "L'architecture est événementielle. Quand l'étudiant modifie une connexion, "
         "l'EventBus prévient le moteur, qui relance le solveur, et les composants "
         "réagissent. C'est propre, modulaire et performant pour la VR.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 8 — LE MOTEUR ÉLECTRIQUE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Le moteur électrique", "08")
puces(s, Inches(0.7), Inches(1.6), Inches(6.6), Inches(4.5), [
    "Le circuit est modélisé comme un graphe de nœuds reliés par des fils.",
    "Un parcours du graphe (BFS) détermine si le circuit est fermé.",
    "Loi d'Ohm appliquée :  I = U / R  (courant = tension / résistance).",
    "Détection automatique : circuit ouvert, court-circuit.",
    "Exemple validé : U = 9 V, R = 100 Ω  →  I ≈ 0,09 A (90 mA).",
    "Le résultat est diffusé à tous les composants en temps réel.",
], size=17, gap=12)
# Schéma de circuit simple
sx, sy, sw2, sh2 = Inches(7.7), Inches(2.0), Inches(4.8), Inches(3.4)
rect(s, sx, sy, sw2, sh2, GRIS_CLAIR, line=BLEU)
texte(s, sx, sy + Inches(0.1), sw2, Inches(0.4),
      "Circuit série de base", size=14, color=BLEU, bold=True, align=PP_ALIGN.CENTER)
# dessin filaire
def ligne(x1, y1, x2, y2, color=BLEU, w=2.5):
    cn = s.shapes.add_connector(2, x1, y1, x2, y2)
    cn.line.color.rgb = color; cn.line.width = Pt(w)
ix, iy, iw, ih = int(sx)+int(Inches(0.6)), int(sy)+int(Inches(0.9)), int(Inches(3.6)), int(Inches(1.8))
ligne(Emu(ix), Emu(iy), Emu(ix+iw), Emu(iy))                 # haut
ligne(Emu(ix), Emu(iy+ih), Emu(ix+iw), Emu(iy+ih))           # bas
ligne(Emu(ix), Emu(iy), Emu(ix), Emu(iy+ih))                 # gauche (batterie)
ligne(Emu(ix+iw), Emu(iy), Emu(ix+iw), Emu(iy+ih))           # droite
texte(s, Emu(ix-int(Inches(0.55))), Emu(iy+int(Inches(0.6))), Inches(0.6), Inches(0.5),
      "9V", size=13, color=ORANGE, bold=True)
rect(s, Emu(ix+int(Inches(1.4))), Emu(iy-int(Inches(0.12))), Inches(0.8), Inches(0.24), ORANGE)
texte(s, Emu(ix+int(Inches(1.3))), Emu(iy-int(Inches(0.55))), Inches(1.0), Inches(0.4),
      "100 Ω", size=12, color=BLEU, bold=True, align=PP_ALIGN.CENTER)
c = s.shapes.add_shape(MSO_SHAPE.OVAL, Emu(ix+int(Inches(1.55))), Emu(iy+ih-int(Inches(0.25))),
                       Inches(0.5), Inches(0.5))
c.fill.solid(); c.fill.fore_color.rgb = RGBColor(0xFF,0xD7,0x4A); c.line.color.rgb = BLEU
texte(s, sx, sy + sh2 - Inches(0.55), sw2, Inches(0.45),
      "I = U / R = 9 / 100 = 0,09 A", size=16, color=BLEU, bold=True, align=PP_ALIGN.CENTER)
notes(s, "Le moteur représente le circuit comme un graphe, vérifie qu'il est fermé, "
         "puis applique la loi d'Ohm. Sur un exemple 9 V / 100 Ω, il calcule 90 mA, "
         "et la lampe s'allume. Il détecte aussi courts-circuits et circuits ouverts.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 9 — LES COMPOSANTS
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Les composants électriques", "09")
comps = [
    ("Batterie", "Source de tension DC"),
    ("Résistance", "Limite le courant"),
    ("Lampe", "S'allume selon le courant"),
    ("Interrupteur", "Ouvre / ferme le circuit"),
    ("Ampèremètre", "Mesure le courant (série)"),
    ("Voltmètre", "Mesure la tension (parallèle)"),
    ("Bobine", "Inductance"),
    ("Condensateur", "Stocke de l'énergie"),
]
for i, (t, d) in enumerate(comps):
    cx = Inches(0.6 + (i % 4) * 3.1)
    cy = Inches(1.8 + (i // 4) * 2.4)
    rect(s, cx, cy, Inches(2.85), Inches(2.0), GRIS_CLAIR, line=BLEU_CLAIR)
    rect(s, cx, cy, Inches(2.85), Inches(0.12), ORANGE)
    texte(s, cx + Inches(0.15), cy + Inches(0.35), Inches(2.55), Inches(0.7),
          t, size=18, color=BLEU, bold=True, align=PP_ALIGN.CENTER)
    texte(s, cx + Inches(0.15), cy + Inches(1.05), Inches(2.55), Inches(0.8),
          d, size=13, color=GRIS, align=PP_ALIGN.CENTER)
notes(s, "Huit composants sont simulés, chacun avec son comportement physique : "
         "batterie, résistance, lampe, interrupteur, ampèremètre, voltmètre, bobine, "
         "condensateur.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 9bis — QU'EST-CE QU'UN COMPOSANT (côté code) ?
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Un composant : comment c'est construit ?", "09")
texte(s, Inches(0.7), Inches(1.35), Inches(12), Inches(0.5),
      "Dans notre projet, chaque composant = un script C# + un modèle 3D + deux bornes.",
      size=16, color=GRIS)
# 3 briques
briques = [
    ("1.  Le script", BLEU,
     "Hérite de la classe de base\nElectricComponent.\n\n"
     "Définit :\n• sa Résistance\n• son Type\n• OnCircuitUpdated() :\n  comment il réagit\n  au courant calculé."),
    ("2.  Le modèle 3D", BLEU_CLAIR,
     "L'objet visible que\nl'on attrape et déplace\n(batterie, lampe…).\n\n"
     "Il reçoit le script\net réagit visuellement\n(la lampe s'allume)."),
    ("3.  Les bornes", ORANGE,
     "Deux points de\nconnexion (CircuitNode)\noù se branchent les fils.\n\n"
     "C'est par là que le\ncourant entre et sort\ndu composant."),
]
for i, (t, c, d) in enumerate(briques):
    cx = Inches(0.6 + i * 4.25)
    rect(s, cx, Inches(2.0), Inches(3.9), Inches(3.5), GRIS_CLAIR, line=c)
    rect(s, cx, Inches(2.0), Inches(3.9), Inches(0.6), c)
    texte(s, cx + Inches(0.2), Inches(2.05), Inches(3.5), Inches(0.5),
          t, size=18, color=BLANC, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    texte(s, cx + Inches(0.25), Inches(2.75), Inches(3.45), Inches(2.6),
          d, size=14, color=GRIS)
rect(s, Inches(0.7), Inches(5.75), Inches(11.9), Inches(1.1), BLEU)
texte(s, Inches(1.0), Inches(5.75), Inches(11.3), Inches(1.1),
      "👉  Ajouter un NOUVEAU composant = écrire un petit script (sa résistance + sa réaction), "
      "lui donner un modèle 3D et deux bornes. Les 8 composants partagent la même base : "
      "seule leur réaction au courant change.",
      size=15, color=BLANC, bold=True, anchor=MSO_ANCHOR.MIDDLE)
notes(s, "Point clé pour comprendre le projet : un composant n'est pas magique. C'est "
         "trois choses — un script C# qui hérite d'une base commune (ElectricComponent) "
         "et définit sa résistance et sa réaction au courant ; un modèle 3D que l'on "
         "manipule ; et deux bornes pour brancher les fils. Pour ajouter un nouveau "
         "composant, il suffit d'écrire un petit script qui dit sa résistance et ce "
         "qu'il fait quand le courant passe — exactement comme la lampe qui s'allume. "
         "Tous nos composants suivent ce même modèle, ce qui rend le système simple à "
         "étendre.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 10 — INTERACTION & IMMERSION
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Interaction & immersion", "10")
puces(s, Inches(0.7), Inches(1.7), Inches(6.2), Inches(4.5), [
    "Saisie à la main des composants (contrôleurs VR) ou à la souris (PC).",
    "Déplacement libre dans la salle de TP.",
    "Connexion des composants par des câbles entre les bornes.",
    "Retour visuel immédiat : la lampe s'allume, le courant circule.",
    "Étiquette flottante avec le nom de chaque composant.",
    "Double mode : Meta Quest (VR) et PC (clavier/souris).",
], size=17, gap=12)
image_cadre(s, P("05_circuit_hud.png"), Inches(7.1), Inches(1.8),
            Inches(5.6), Inches(3.4), "Composants & affichage des mesures (V, A, Ω, W)")
notes(s, "L'immersion repose sur la saisie directe : on attrape les composants, on "
         "se déplace, on relie par des câbles, et le résultat est immédiat. "
         "L'application fonctionne en VR et sur PC.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 11 — PÉDAGOGIE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Pédagogie — TP guidés", "11")
puces(s, Inches(0.7), Inches(1.7), Inches(7.0), Inches(4.5), [
    "Des TP définis sous forme de données (ScriptableObjects) :",
    "    – TP1 : Loi d'Ohm (circuit série batterie-résistance-lampe).",
    "    – TP2 : Diviseur de tension.",
    "    – TP3 : Circuit parallèle (loi des nœuds).",
    "Chaque TP a des étapes guidées et une solution attendue.",
    "Validation automatique : V, I, R comparés aux valeurs cibles (± tolérance).",
    "Feedback pédagogique : réussite / erreur, indices, score.",
], size=16, gap=10)
rect(s, Inches(8.1), Inches(2.0), Inches(4.6), Inches(3.5), BLEU)
texte(s, Inches(8.35), Inches(2.2), Inches(4.1), Inches(0.6),
      "TP1 — Loi d'Ohm", size=20, color=ORANGE, bold=True)
texte(s, Inches(8.35), Inches(2.9), Inches(4.1), Inches(2.4),
      "Objectif :\nRéaliser un circuit série et\nvérifier I = U / R.\n\n"
      "Solution attendue :\nU = 9 V\nI = 0,09 A\nR = 100 Ω\nTolérance : 5 %",
      size=16, color=BLANC)
notes(s, "La dimension pédagogique : des TP guidés avec étapes et solution attendue. "
         "Le système valide automatiquement les mesures et donne un retour à l'étudiant.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 12 — STACK TECHNIQUE
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Stack technique", "12")
stack = [
    ("Unity 6 (URP)", "Moteur 3D temps réel, rendu URP optimisé."),
    ("XR Interaction Toolkit 3.4", "Interactions VR (saisie, déplacement)."),
    ("OpenXR", "Compatibilité Meta Quest + PC VR."),
    ("C# — Architecture événementielle", "Code modulaire, performant, sans alloc en boucle."),
    ("0 € de budget", "Uniquement des assets gratuits et du code maison."),
    ("Cible 72 FPS sur Quest", "Règles strictes de performance VR."),
]
for i, (t, d) in enumerate(stack):
    cy = Inches(1.7 + i * 0.9)
    rect(s, Inches(0.7), cy, Inches(0.18), Inches(0.7), ORANGE)
    texte(s, Inches(1.1), cy, Inches(4.3), Inches(0.7),
          t, size=18, color=BLEU, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    texte(s, Inches(5.6), cy, Inches(7.0), Inches(0.7),
          d, size=15, color=GRIS, anchor=MSO_ANCHOR.MIDDLE)
notes(s, "Côté technique : Unity 6 avec URP, XR Interaction Toolkit et OpenXR pour le "
         "Quest, du C# en architecture événementielle, le tout à budget nul et avec "
         "une cible de 72 images par seconde.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 13 — RÉSULTATS : PROJET TERMINÉ
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s)
bandeau_titre(s, "Résultats — un projet abouti", "13")
texte(s, Inches(0.7), Inches(1.45), Inches(11.9), Inches(0.5),
      "✅  Le projet est fonctionnel de bout en bout.", size=22,
      color=RGBColor(0x1E,0x8A,0x3C), bold=True)
puces(s, Inches(0.7), Inches(2.1), Inches(6.4), Inches(4.0), [
    "Moteur électrique validé : la lampe s'allume réellement.",
    "Loi d'Ohm calculée correctement (90 mA sur l'exemple).",
    "Salle de TP 3D complète avec l'identité ENSAM.",
    "Modèles 3D réels reliés au moteur électrique.",
    "Saisie et déplacement des composants (VR + PC).",
    "Assemblage de circuits par câbles entre les bornes.",
    "TP guidés avec validation automatique (loi d'Ohm).",
], size=16, gap=11)
image_cadre(s, P("04_components_bench.png"), Inches(7.4), Inches(2.1),
            Inches(5.3), Inches(2.5), "Composants & mesures dans l'application")
rect(s, Inches(7.4), Inches(4.9), Inches(5.3), Inches(1.6), BLEU)
texte(s, Inches(7.65), Inches(4.9), Inches(4.8), Inches(1.6),
      "Objectif atteint :\nun laboratoire d'électricité\nvirtuel complet et utilisable.",
      size=17, color=BLANC, bold=True, anchor=MSO_ANCHOR.MIDDLE, align=PP_ALIGN.CENTER)
notes(s, "Le projet est abouti : le moteur électrique fonctionne de bout en bout, la "
         "lampe s'allume, la loi d'Ohm est correcte. La salle, les modèles, "
         "l'interaction, l'assemblage par câbles et les TP guidés sont en place. "
         "L'objectif est atteint : un laboratoire d'électricité virtuel complet "
         "et utilisable.")

# ═════════════════════════════════════════════════════════════════════════════
# SLIDE 14 — CONCLUSION
# ═════════════════════════════════════════════════════════════════════════════
s = prs.slides.add_slide(BLANK); fond(s, BLEU)
texte(s, Inches(0.8), Inches(0.9), Inches(11.7), Inches(0.9),
      "Conclusion", size=36, color=ORANGE, bold=True, align=PP_ALIGN.CENTER)
rect(s, Inches(2.0), Inches(1.95), Inches(9.3), Inches(0.05), ORANGE)
texte(s, Inches(1.2), Inches(2.4), Inches(11), Inches(2.4),
      "VR Electric Lab est un laboratoire d'électricité immersif, "
      "sûr, gratuit et illimité.\n\n"
      "Il permet à chaque étudiant d'assembler de vrais circuits avec ses mains "
      "et d'en observer le comportement en temps réel — en VR comme sur PC.\n\n"
      "Un projet complet, abouti, et prêt à être présenté et utilisé.",
      size=19, color=BLANC, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)
texte(s, 0, Inches(5.9), SW, Inches(1.0),
      "Merci de votre attention", size=32, color=ORANGE, bold=True, align=PP_ALIGN.CENTER)
texte(s, 0, Inches(6.8), SW, Inches(0.5),
      "Saad El Khader  •  Walid El Majdi  —  ENSAM", size=15,
      color=GRIS_CLAIR, align=PP_ALIGN.CENTER)
notes(s, "En conclusion : VR Electric Lab est un laboratoire immersif, sûr, gratuit et "
         "illimité, qui permet d'assembler de vrais circuits à la main et d'en voir le "
         "résultat en temps réel, en VR comme sur PC. C'est un projet complet et abouti. "
         "Merci de votre attention — nous sommes prêts à répondre à vos questions.")

# ─── Sauvegarde ──────────────────────────────────────────────────────────────
out = os.path.join(os.path.dirname(__file__), "VR_Electric_Lab_ENSAM.pptx")
nb = len(prs.slides.__iter__.__self__._sldIdLst)
try:
    prs.save(out)
    print("OK ->", out, "(", nb, "slides )")
except PermissionError:
    # Fichier ouvert dans PowerPoint : on sauvegarde une copie horodatée.
    import time
    alt = out.replace(".pptx", "_" + time.strftime("%H%M%S") + ".pptx")
    prs.save(alt)
    print("Fichier principal verrouillé (ouvert dans PowerPoint).")
    print("Copie enregistrée ->", alt, "(", nb, "slides )")
