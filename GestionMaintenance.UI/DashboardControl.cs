#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using GestionMaintenance;
using GestionMaintenance.Data;

namespace GestionMaintenance.UI
{
    public sealed class DashboardControl : UserControl
    {
        private readonly Func<AppDbContext> _creerContexte;
        private readonly Action _ouvrirEquipements;
        private readonly Action _ouvrirInterventions;

        private readonly Color fond = Color.FromArgb(245, 247, 251);
        private readonly Color navy = Color.FromArgb(25, 39, 62);
        private readonly Color bleu = Color.FromArgb(47, 111, 237);
        private readonly Color vert = Color.FromArgb(28, 166, 116);
        private readonly Color rouge = Color.FromArgb(224, 76, 89);
        private readonly Color orange = Color.FromArgb(235, 155, 55);
        private readonly Color gris = Color.FromArgb(112, 125, 145);

        private readonly FlowLayoutPanel cartes = new();
        private readonly DonutGraphique donut = new();
        private readonly CourbeGraphique courbe = new();
        private readonly BarresGraphique barres = new();
        private readonly FlowLayoutPanel listeAlertes = new();

        public DashboardControl(
            Func<AppDbContext> creerContexte,
            Action ouvrirEquipements,
            Action ouvrirInterventions)
        {
            _creerContexte = creerContexte;
            _ouvrirEquipements = ouvrirEquipements;
            _ouvrirInterventions = ouvrirInterventions;

            Dock = DockStyle.Fill;
            BackColor = fond;
            Font = new Font("Segoe UI", 9F);

            ConstruireInterface();
            Load += (_, _) => Actualiser();
        }

        private void ConstruireInterface()
        {
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = fond
            };
            Controls.Add(scroll);

            var contenu = new TableLayoutPanel
            {
                Location = new Point(0, 0),
                Width = 1500,
                Height = 900,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(25, 18, 25, 20),
                BackColor = fond,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            contenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            contenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            contenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 330));
            contenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 285));
            scroll.Controls.Add(contenu);

            var entete = new Panel { Dock = DockStyle.Fill };
            entete.Controls.Add(new Label
            {
                Text = "Vue générale",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true,
                Location = new Point(0, 2)
            });
            entete.Controls.Add(new Label
            {
                Text = "Suivi de votre activité de maintenance",
                ForeColor = gris,
                AutoSize = true,
                Location = new Point(2, 43)
            });

            var btnActualiser = new Button
            {
                Text = "Actualiser",
                Size = new Size(125, 38),
                Location = new Point(1315, 10),
                BackColor = bleu,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnActualiser.FlatAppearance.BorderSize = 0;
            btnActualiser.Click += (_, _) => Actualiser();
            entete.Controls.Add(btnActualiser);
            contenu.Controls.Add(entete, 0, 0);

            cartes.Dock = DockStyle.Fill;
            cartes.WrapContents = false;
            cartes.AutoScroll = true;
            cartes.FlowDirection = FlowDirection.LeftToRight;
            cartes.Padding = new Padding(0, 5, 0, 5);
            contenu.Controls.Add(cartes, 0, 1);

            var ligneGraphiques = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = fond,
                Padding = new Padding(0, 10, 0, 10)
            };
            ligneGraphiques.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            ligneGraphiques.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            ligneGraphiques.Controls.Add(CreerCarteGraphique("Répartition des équipements", donut), 0, 0);
            ligneGraphiques.Controls.Add(CreerCarteGraphique("Évolution des interventions - 6 mois", courbe), 1, 0);
            contenu.Controls.Add(ligneGraphiques, 0, 2);

            var ligneBasse = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = fond,
                Padding = new Padding(0, 8, 0, 0)
            };
            ligneBasse.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            ligneBasse.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            ligneBasse.Controls.Add(CreerCarteGraphique("Interventions par statut", barres), 0, 0);
            ligneBasse.Controls.Add(CreerCarteAlertes(), 1, 0);
            contenu.Controls.Add(ligneBasse, 0, 3);
        }

        private Panel CreerCarteGraphique(string titre, Control graphique)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15),
                Margin = new Padding(0, 0, 12, 0)
            };
            panel.Paint += (_, e) =>
            {
                using var p = new Pen(Color.FromArgb(229, 234, 242));
                e.Graphics.DrawRectangle(p, 0, 0, panel.Width - 1, panel.Height - 1);
            };

            var label = new Label
            {
                Text = titre,
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = navy,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            graphique.Dock = DockStyle.Fill;
            panel.Controls.Add(graphique);
            panel.Controls.Add(label);
            return panel;
        }

        private Panel CreerCarteAlertes()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            panel.Paint += (_, e) =>
            {
                using var p = new Pen(Color.FromArgb(229, 234, 242));
                e.Graphics.DrawRectangle(p, 0, 0, panel.Width - 1, panel.Height - 1);
            };

            panel.Controls.Add(listeAlertes);
            listeAlertes.Dock = DockStyle.Fill;
            listeAlertes.FlowDirection = FlowDirection.TopDown;
            listeAlertes.WrapContents = false;
            listeAlertes.AutoScroll = true;

            panel.Controls.Add(new Label
            {
                Text = "Alertes de stock",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = navy,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });
            return panel;
        }

        private void AjouterCarte(string titre, string valeur, string sousTitre, Color couleur)
        {
            var panel = new Panel
            {
                Size = new Size(205, 104),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0)
            };
            panel.Paint += (_, e) =>
            {
                using var b = new SolidBrush(couleur);
                e.Graphics.FillRectangle(b, 0, 0, 4, panel.Height);
                using var p = new Pen(Color.FromArgb(229, 234, 242));
                e.Graphics.DrawRectangle(p, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = titre,
                Location = new Point(14, 10),
                AutoSize = true,
                ForeColor = gris
            });
            panel.Controls.Add(new Label
            {
                Text = valeur,
                Location = new Point(12, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = navy
            });
            panel.Controls.Add(new Label
            {
                Text = sousTitre,
                Location = new Point(14, 78),
                AutoSize = true,
                ForeColor = gris,
                Font = new Font("Segoe UI", 8F)
            });
            cartes.Controls.Add(panel);
        }

        public void Actualiser()
        {
            try
            {
                using var db = _creerContexte();

                var equipements = db.Equipements.AsNoTracking().ToList();
                var interventions = db.Interventions.AsNoTracking().ToList();
                var pieces = db.PiecesDetachees.AsNoTracking().ToList();

                int total = equipements.Count;
                int service = equipements.Count(e => e.Statut.ToString() == "EnService");
                int panne = equipements.Count(e => e.Statut.ToString() == "EnPanne");
                int maintenance = equipements.Count(e => e.Statut.ToString() == "EnMaintenance");
                int horsService = equipements.Count(e => e.Statut.ToString() == "HorsService");
                int actives = interventions.Count(i =>
                    i.Statut.ToString() == "Planifiee" || i.Statut.ToString() == "EnCours");
                int stockAlerte = pieces.Count(p => p.EstEnAlerte);

                double taux = total == 0 ? 0 : service * 100.0 / total;

                cartes.SuspendLayout();
                cartes.Controls.Clear();
                AjouterCarte("Équipements", total.ToString(), "Parc enregistré", bleu);
                AjouterCarte("Disponibilité", taux.ToString("0") + "%", "Équipements en service", vert);
                AjouterCarte("En panne", panne.ToString(), "À traiter en priorité", rouge);
                AjouterCarte("Interventions actives", actives.ToString(), "Planifiées ou en cours", orange);
                AjouterCarte("Stock à surveiller", stockAlerte.ToString(), "Pièces sous le seuil", gris);
                cartes.ResumeLayout();

                donut.Definir(new[]
                {
                    new DonutSegment("En service", service, vert),
                    new DonutSegment("En panne", panne, rouge),
                    new DonutSegment("Maintenance", maintenance, orange),
                    new DonutSegment("Hors service", horsService, gris)
                }, total);

                DateTime premierMois = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
                var points = new List<DonutPoint>();
                for (int n = 0; n < 6; n++)
                {
                    DateTime mois = premierMois.AddMonths(n);
                    int nombre = interventions.Count(i =>
                        i.DatePlanifiee.Year == mois.Year && i.DatePlanifiee.Month == mois.Month);
                    points.Add(new DonutPoint(mois.ToString("MMM"), nombre));
                }
                courbe.Definir(points);

                barres.Definir(new[]
                {
                    new StatBar("Planifiées", interventions.Count(i => i.Statut.ToString() == "Planifiee"), bleu),
                    new StatBar("En cours", interventions.Count(i => i.Statut.ToString() == "EnCours"), orange),
                    new StatBar("Terminées", interventions.Count(i => i.Statut.ToString() == "Terminee"), vert),
                    new StatBar("Annulées", interventions.Count(i => i.Statut.ToString() == "Annulee"), gris)
                });

                AfficherAlertes(pieces.Where(p => p.EstEnAlerte)
                    .OrderBy(p => p.Stock)
                    .Take(10)
                    .Select(p => p.Reference + " — " + p.Designation + " (stock : " + p.Stock + ")")
                    .ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement du tableau de bord :\n\n" + ex.Message,
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AfficherAlertes(List<string> alertes)
        {
            listeAlertes.SuspendLayout();
            listeAlertes.Controls.Clear();

            if (alertes.Count == 0)
            {
                listeAlertes.Controls.Add(new Label
                {
                    Text = "Aucune alerte. Les stocks sont au-dessus du seuil.",
                    AutoSize = true,
                    MaximumSize = new Size(360, 0),
                    ForeColor = vert,
                    Padding = new Padding(5, 12, 5, 12)
                });
            }
            else
            {
                foreach (string texte in alertes)
                {
                    listeAlertes.Controls.Add(new Label
                    {
                        Text = "●  " + texte,
                        AutoSize = true,
                        MaximumSize = new Size(360, 0),
                        BackColor = Color.FromArgb(255, 247, 237),
                        ForeColor = Color.FromArgb(160, 75, 35),
                        Padding = new Padding(8),
                        Margin = new Padding(0, 0, 0, 7)
                    });
                }
            }
            listeAlertes.ResumeLayout();
        }
    }

    internal abstract class GraphiqueAnime : Panel
    {
   protected readonly System.Windows.Forms.Timer timer =
    new System.Windows.Forms.Timer { Interval = 16 };
        protected float progression;
        protected readonly Color couleurTexte = Color.FromArgb(75, 88, 108);
        protected readonly Color couleurGrille = Color.FromArgb(232, 237, 244);

        protected GraphiqueAnime()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            timer.Tick += (_, _) =>
            {
                progression = Math.Min(1f, progression + 0.05f);
                Invalidate();
                if (progression >= 1f) timer.Stop();
            };
        }

        protected void Animer()
        {
            progression = 0;
            timer.Stop();
            timer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }
    }

    internal sealed class DonutSegment
    {
        public string Nom { get; }
        public int Valeur { get; }
        public Color Couleur { get; }
        public DonutSegment(string nom, int valeur, Color couleur)
        {
            Nom = nom; Valeur = valeur; Couleur = couleur;
        }
    }

    internal sealed class DonutPoint
    {
        public string Nom { get; }
        public int Valeur { get; }
        public DonutPoint(string nom, int valeur) { Nom = nom; Valeur = valeur; }
    }

    internal sealed class StatBar
    {
        public string Nom { get; }
        public int Valeur { get; }
        public Color Couleur { get; }
        public StatBar(string nom, int valeur, Color couleur)
        {
            Nom = nom; Valeur = valeur; Couleur = couleur;
        }
    }

    internal sealed class DonutGraphique : GraphiqueAnime
    {
        private DonutSegment[] segments = Array.Empty<DonutSegment>();
        private int total;

        public void Definir(DonutSegment[] valeurs, int totalValeur)
        {
            segments = valeurs;
            total = totalValeur;
            Animer();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            float taille = Math.Min(Width * 0.62f, Height - 65);
            if (taille < 45) return;

            var zone = new RectangleF((Width - taille) / 2f, 8, taille, taille);
            using (var fond = new Pen(Color.FromArgb(239, 242, 247), 18))
                e.Graphics.DrawArc(fond, zone, -90, 360);

            float angle = -90;
            foreach (var segment in segments)
            {
                if (total <= 0 || segment.Valeur <= 0) continue;
                float sweep = 360f * segment.Valeur / total * progression;
                using var pen = new Pen(segment.Couleur, 18)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                e.Graphics.DrawArc(pen, zone, angle, Math.Max(0.1f, sweep));
                angle += 360f * segment.Valeur / total;
            }

            using var fontTotal = new Font("Segoe UI", 19F, FontStyle.Bold);
            using var fontPetit = new Font("Segoe UI", 8F);
            using var pinceau = new SolidBrush(Color.FromArgb(25, 39, 62));
            using var gris = new SolidBrush(couleurTexte);
            var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(total.ToString(), fontTotal, pinceau, zone, format);
            var sousZone = new RectangleF(zone.X, zone.Y + taille / 2f + 17, taille, 18);
            e.Graphics.DrawString("équipements", fontPetit, gris, sousZone, format);

            int y = (int)taille + 20;
            int x = 8;
            foreach (var segment in segments)
            {
                using var b = new SolidBrush(segment.Couleur);
                e.Graphics.FillEllipse(b, x, y + 3, 9, 9);
                using var f = new Font("Segoe UI", 8F);
                using var br = new SolidBrush(couleurTexte);
                e.Graphics.DrawString(segment.Nom + " : " + segment.Valeur, f, br, x + 14, y);
                x += Math.Max(105, Width / 2);
                if (x > Width - 105) { x = 8; y += 19; }
            }
        }
    }

    internal sealed class CourbeGraphique : GraphiqueAnime
    {
        private List<DonutPoint> points = new();

        public void Definir(List<DonutPoint> valeurs)
        {
            points = valeurs;
            Animer();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (points.Count == 0) return;

            int gauche = 35, droite = 18, haut = 18, bas = 32;
            float largeur = Math.Max(1, Width - gauche - droite);
            float hauteur = Math.Max(1, Height - haut - bas);
            int max = Math.Max(1, points.Max(p => p.Valeur));

            using var penGrille = new Pen(couleurGrille);
            using var brushTexte = new SolidBrush(couleurTexte);
            using var font = new Font("Segoe UI", 8F);

            for (int i = 0; i <= 4; i++)
            {
                float y = haut + hauteur * i / 4f;
                e.Graphics.DrawLine(penGrille, gauche, y, Width - droite, y);
                int valeur = (int)Math.Round(max * (4 - i) / 4.0);
                e.Graphics.DrawString(valeur.ToString(), font, brushTexte, 2, y - 7);
            }

            var coords = new List<PointF>();
            for (int i = 0; i < points.Count; i++)
            {
                float x = gauche + largeur * i / Math.Max(1, points.Count - 1);
                float y = haut + hauteur - (float)points[i].Valeur / max * hauteur;
                coords.Add(new PointF(x, y));
                e.Graphics.DrawString(points[i].Nom, font, brushTexte, x - 14, Height - bas + 7);
            }

            int nombre = Math.Max(1, (int)Math.Ceiling(coords.Count * progression));
            var visibles = coords.Take(nombre).ToArray();
            if (visibles.Length >= 2)
            {
                using var pen = new Pen(Color.FromArgb(47, 111, 237), 3)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                e.Graphics.DrawLines(pen, visibles);
            }

            using var pointBrush = new SolidBrush(Color.FromArgb(47, 111, 237));
            foreach (var point in visibles)
                e.Graphics.FillEllipse(pointBrush, point.X - 4, point.Y - 4, 8, 8);
        }
    }

    internal sealed class BarresGraphique : GraphiqueAnime
    {
        private StatBar[] barres = Array.Empty<StatBar>();

        public void Definir(StatBar[] valeurs)
        {
            barres = valeurs;
            Animer();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (barres.Length == 0) return;

            int max = Math.Max(1, barres.Max(b => b.Valeur));
            int xDebut = 95;
            int xValeur = 35;
            int hauteurLigne = Math.Max(34, (Height - 20) / barres.Length);
            using var font = new Font("Segoe UI", 8F);
            using var brushTexte = new SolidBrush(couleurTexte);

            for (int i = 0; i < barres.Length; i++)
            {
                var item = barres[i];
                int y = 12 + i * hauteurLigne;
                int largeurMax = Math.Max(10, Width - xDebut - xValeur - 10);
                int largeur = (int)(largeurMax * item.Valeur / (double)max * progression);

                e.Graphics.DrawString(item.Nom, font, brushTexte, 2, y + 2);
                using var brushFond = new SolidBrush(Color.FromArgb(241, 244, 249));
                using var brushCouleur = new SolidBrush(item.Couleur);
                e.Graphics.FillRectangle(brushFond, xDebut, y, largeurMax, 16);
                e.Graphics.FillRectangle(brushCouleur, xDebut, y, largeur, 16);
                e.Graphics.DrawString(item.Valeur.ToString(), font, brushTexte, xDebut + largeurMax + 5, y + 1);
            }
        }
    }
}
