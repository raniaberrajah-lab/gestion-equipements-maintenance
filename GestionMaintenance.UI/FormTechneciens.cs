#nullable enable
using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using GestionMaintenance;
using GestionMaintenance.Data;

namespace GestionMaintenance.UI
{
    /// <summary>
    /// Module de gestion des techniciens : recherche, filtres et CRUD SQLite.
    /// À placer dans le projet GestionMaintenance.UI.
    /// </summary>
    public class FormTechniciens : UserControl
    {
        private readonly Color fond = Color.FromArgb(245, 247, 250);
        private readonly Color sombre = Color.FromArgb(24, 35, 55);
        private readonly Color bleu = Color.FromArgb(37, 99, 235);
        private readonly Color vert = Color.FromArgb(22, 163, 74);
        private readonly Color rouge = Color.FromArgb(220, 38, 38);

        private readonly string cheminBD;
        private readonly DataGridView tableau = new();
        private readonly TextBox recherche = new();
        private readonly ComboBox filtreSpecialite = new();
        private readonly Label lblTotal = new();
        private readonly Label lblSelection = new();

        public FormTechniciens()
        {
            cheminBD = ObtenirCheminBase();

            BackColor = fond;
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 9.5f);

            ConstruireInterface();
            ChargerTechniciens();
        }

        private static string ObtenirCheminBase()
        {
            string dossierProjet = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

            return System.IO.Path.Combine(dossierProjet, "gestion-maintenance.db");
        }

        private AppDbContext CreerContexte()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={cheminBD}")
                .Options;

            return new AppDbContext(options);
        }

        private void ConstruireInterface()
        {
            Controls.Clear();

            var page = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(28, 22, 28, 20),
                BackColor = fond
            };
            Controls.Add(page);

            var titre = new Label
            {
                Text = "Gestion des techniciens",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = sombre,
                AutoSize = true,
                Location = new Point(28, 20)
            };
            page.Controls.Add(titre);

            var sousTitre = new Label
            {
                Text = "Gérer les profils, les spécialités et les taux horaires",
                ForeColor = Color.FromArgb(105, 115, 130),
                AutoSize = true,
                Location = new Point(30, 62)
            };
            page.Controls.Add(sousTitre);

            var bandeau = new Panel
            {
                Location = new Point(28, 100),
                Size = new Size(900, 74),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(14)
            };
            page.Controls.Add(bandeau);

            recherche.PlaceholderText = "Rechercher par nom, prénom, email ou téléphone...";
            recherche.Location = new Point(14, 18);
            recherche.Size = new Size(360, 36);
            recherche.Font = new Font("Segoe UI", 9.5f);
            recherche.TextChanged += (_, _) => AppliquerFiltres();
            bandeau.Controls.Add(recherche);

            var lblFiltre = new Label
            {
                Text = "Spécialité",
                Location = new Point(395, 8),
                AutoSize = true,
                ForeColor = Color.DimGray
            };
            bandeau.Controls.Add(lblFiltre);

            filtreSpecialite.DropDownStyle = ComboBoxStyle.DropDownList;
            filtreSpecialite.Location = new Point(395, 29);
            filtreSpecialite.Size = new Size(185, 32);
            filtreSpecialite.Items.Add("Toutes les spécialités");
            foreach (Specialite specialite in Enum.GetValues(typeof(Specialite)))
                filtreSpecialite.Items.Add(specialite);
            filtreSpecialite.SelectedIndex = 0;
            filtreSpecialite.SelectedIndexChanged += (_, _) => AppliquerFiltres();
            bandeau.Controls.Add(filtreSpecialite);

            var btnReinitialiser = Bouton("Réinitialiser", 600, 18, 125, Color.FromArgb(100, 116, 139));
            btnReinitialiser.Click += (_, _) =>
            {
                recherche.Clear();
                filtreSpecialite.SelectedIndex = 0;
                ChargerTechniciens();
            };
            bandeau.Controls.Add(btnReinitialiser);

            var btnActualiser = Bouton("Actualiser", 740, 18, 125, bleu);
            btnActualiser.Click += (_, _) => ChargerTechniciens();
            bandeau.Controls.Add(btnActualiser);

            var actions = new Panel
            {
                Location = new Point(28, 190),
                Size = new Size(900, 48),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            page.Controls.Add(actions);

            var btnAjouter = Bouton("+ Nouveau technicien", 0, 4, 175, vert);
            btnAjouter.Click += (_, _) => AjouterTechnicien();
            actions.Controls.Add(btnAjouter);

            var btnModifier = Bouton("Modifier", 190, 4, 115, bleu);
            btnModifier.Click += (_, _) => ModifierTechnicien();
            actions.Controls.Add(btnModifier);

            var btnSupprimer = Bouton("Supprimer", 320, 4, 115, rouge);
            btnSupprimer.Click += (_, _) => SupprimerTechnicien();
            actions.Controls.Add(btnSupprimer);

            lblTotal.Text = "0 technicien";
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(465, 15);
            lblTotal.ForeColor = Color.FromArgb(75, 85, 99);
            lblTotal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            actions.Controls.Add(lblTotal);

            var carteTableau = new Panel
            {
                Location = new Point(28, 250),
                Size = new Size(900, 360),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(12)
            };
            page.Controls.Add(carteTableau);

            tableau.Dock = DockStyle.Fill;
            tableau.BackgroundColor = Color.White;
            tableau.BorderStyle = BorderStyle.None;
            tableau.ReadOnly = true;
            tableau.MultiSelect = false;
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau.AllowUserToAddRows = false;
            tableau.AllowUserToDeleteRows = false;
            tableau.AllowUserToResizeRows = false;
            tableau.RowHeadersVisible = false;
            tableau.AutoGenerateColumns = false;
            tableau.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableau.EnableHeadersVisualStyles = false;
            tableau.ColumnHeadersHeight = 42;
            tableau.RowTemplate.Height = 38;
            tableau.ColumnHeadersDefaultCellStyle.BackColor = sombre;
            tableau.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tableau.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            tableau.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            tableau.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            tableau.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            tableau.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            tableau.SelectionChanged += (_, _) => MettreAJourSelection();
            tableau.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) ModifierTechnicien();
            };

            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Technicien.Id),
                HeaderText = "ID",
                FillWeight = 45
            });
            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NomComplet",
                DataPropertyName = nameof(LigneTechnicien.NomComplet),
                HeaderText = "Technicien",
                FillWeight = 125
            });
            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Technicien.Email),
                HeaderText = "Email",
                FillWeight = 145
            });
            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Technicien.Telephone),
                HeaderText = "Téléphone",
                FillWeight = 90
            });
            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Technicien.Specialite),
                HeaderText = "Spécialité",
                FillWeight = 90
            });
            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Technicien.TauxHoraire),
                HeaderText = "Taux (DT/h)",
                FillWeight = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            carteTableau.Controls.Add(tableau);

            lblSelection.Text = "Double-cliquez sur une ligne pour modifier un technicien.";
            lblSelection.AutoSize = true;
            lblSelection.Location = new Point(30, 620);
            lblSelection.ForeColor = Color.Gray;
            page.Controls.Add(lblSelection);

            page.Resize += (_, _) =>
            {
                bandeau.Width = Math.Max(700, page.ClientSize.Width - 56);
                actions.Width = bandeau.Width;
                carteTableau.Width = bandeau.Width;
                carteTableau.Height = Math.Max(260, page.ClientSize.Height - 285);
            };
        }

        private Button Bouton(string texte, int x, int y, int largeur, Color couleur)
        {
            var bouton = new Button
            {
                Text = texte,
                Location = new Point(x, y),
                Size = new Size(largeur, 36),
                BackColor = couleur,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            bouton.FlatAppearance.BorderSize = 0;
            bouton.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(couleur, 0.12f);
            return bouton;
        }

        private void ChargerTechniciens()
        {
            try
            {
                using var db = CreerContexte();
                var liste = db.Techniciens
                    .AsNoTracking()
                    .OrderBy(t => t.Nom)
                    .ThenBy(t => t.Prenom)
                    .ToList();

                tableau.DataSource = liste.Select(t => new LigneTechnicien
                {
                    Id = t.Id,
                    NomComplet = t.NomComplet,
                    Email = t.Email,
                    Telephone = t.Telephone,
                    Specialite = t.Specialite.ToString(),
                    TauxHoraire = t.TauxHoraire
                }).ToList();

                lblTotal.Text = $"{liste.Count} technicien(s)";
                MettreAJourSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les techniciens.\n\n" + ex.Message,
                    "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AppliquerFiltres()
        {
            try
            {
                using var db = CreerContexte();
                var liste = db.Techniciens.AsNoTracking().ToList();

                string terme = recherche.Text.Trim();
                if (!string.IsNullOrWhiteSpace(terme))
                {
                    liste = liste.Where(t =>
                        t.NomComplet.Contains(terme, StringComparison.OrdinalIgnoreCase) ||
                        t.Email.Contains(terme, StringComparison.OrdinalIgnoreCase) ||
                        t.Telephone.Contains(terme, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                if (filtreSpecialite.SelectedItem is Specialite specialite)
                    liste = liste.Where(t => t.Specialite == specialite).ToList();

                var lignes = liste
                    .OrderBy(t => t.Nom)
                    .ThenBy(t => t.Prenom)
                    .Select(t => new LigneTechnicien
                    {
                        Id = t.Id,
                        NomComplet = t.NomComplet,
                        Email = t.Email,
                        Telephone = t.Telephone,
                        Specialite = t.Specialite.ToString(),
                        TauxHoraire = t.TauxHoraire
                    }).ToList();

                tableau.DataSource = lignes;
                lblTotal.Text = $"{lignes.Count} résultat(s)";
                MettreAJourSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur pendant la recherche : " + ex.Message,
                    "Recherche", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? IdSelectionne()
        {
            return tableau.CurrentRow?.DataBoundItem is LigneTechnicien ligne
                ? ligne.Id
                : null;
        }

        private void MettreAJourSelection()
        {
            lblSelection.Text = IdSelectionne() is int id
                ? $"Technicien sélectionné : #{id} — double-cliquez pour modifier."
                : "Sélectionnez un technicien dans le tableau.";
        }

        private void AjouterTechnicien()
        {
            using var dialogue = new FormTechnicienDialog();
            if (dialogue.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                using var db = CreerContexte();

                string email = dialogue.EmailSaisi.Trim();
                string telephone = dialogue.TelephoneSaisi.Trim();

                if (db.Techniciens.Any(t => t.Email.ToLower() == email.ToLower()))
                {
                    MessageBox.Show("Cette adresse email est déjà utilisée.",
                        "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (db.Techniciens.Any(t => t.Telephone == telephone))
                {
                    MessageBox.Show("Ce numéro de téléphone est déjà utilisé.",
                        "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Personne.Id est en lecture seule dans le modèle actuel :
                // on attribue donc un identifiant explicite pour éviter une clé à zéro.
                int nouvelId = db.Techniciens.Select(t => (int?)t.Id).Max() ?? 0;
                nouvelId++;

                var technicien = new Technicien(
                    nouvelId,
                    dialogue.NomSaisi,
                    dialogue.PrenomSaisi,
                    email,
                    telephone,
                    dialogue.SpecialiteSaisie,
                    dialogue.TauxSaisi);

                db.Techniciens.Add(technicien);
                db.SaveChanges();

                ChargerTechniciens();
                MessageBox.Show("Le technicien a été ajouté avec succès.",
                    "Enregistrement réussi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du technicien.\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModifierTechnicien()
        {
            int? id = IdSelectionne();
            if (id == null)
            {
                MessageBox.Show("Sélectionnez d'abord un technicien.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var db = CreerContexte();
                var technicien = db.Techniciens.FirstOrDefault(t => t.Id == id.Value);

                if (technicien == null)
                {
                    MessageBox.Show("Ce technicien n'existe plus dans la base de données.",
                        "Introuvable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ChargerTechniciens();
                    return;
                }

                using var dialogue = new FormTechnicienDialog(technicien);
                if (dialogue.ShowDialog(FindForm()) != DialogResult.OK)
                    return;

                string email = dialogue.EmailSaisi.Trim();
                string telephone = dialogue.TelephoneSaisi.Trim();

                if (db.Techniciens.Any(t => t.Id != id.Value &&
                    t.Email.ToLower() == email.ToLower()))
                {
                    MessageBox.Show("Cette adresse email appartient déjà à un autre technicien.",
                        "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (db.Techniciens.Any(t => t.Id != id.Value && t.Telephone == telephone))
                {
                    MessageBox.Show("Ce numéro de téléphone appartient déjà à un autre technicien.",
                        "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                technicien.Nom = dialogue.NomSaisi;
                technicien.Prenom = dialogue.PrenomSaisi;
                technicien.Email = email;
                technicien.Telephone = telephone;
                technicien.Specialite = dialogue.SpecialiteSaisie;
                technicien.TauxHoraire = dialogue.TauxSaisi;

                db.SaveChanges();
                ChargerTechniciens();

                MessageBox.Show("Les informations du technicien ont été mises à jour.",
                    "Modification réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification.\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SupprimerTechnicien()
        {
            int? id = IdSelectionne();
            if (id == null)
            {
                MessageBox.Show("Sélectionnez d'abord un technicien.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmation = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce technicien ?\nCette action est irréversible.",
                "Confirmer la suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                using var db = CreerContexte();
                var technicien = db.Techniciens.FirstOrDefault(t => t.Id == id.Value);

                if (technicien == null)
                {
                    MessageBox.Show("Technicien introuvable.");
                    ChargerTechniciens();
                    return;
                }

                db.Techniciens.Remove(technicien);
                db.SaveChanges();
                ChargerTechniciens();

                MessageBox.Show("Le technicien a été supprimé.",
                    "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "La suppression est impossible : ce technicien est peut-être associé à une intervention.",
                    "Suppression refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression.\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class LigneTechnicien
        {
            public int Id { get; set; }
            public string NomComplet { get; set; } = "";
            public string Email { get; set; } = "";
            public string Telephone { get; set; } = "";
            public string Specialite { get; set; } = "";
            public decimal TauxHoraire { get; set; }
        }
    }

    /// <summary>Fenêtre de saisie et de validation d'un technicien.</summary>
    public class FormTechnicienDialog : Form
    {
        private readonly Color sombre = Color.FromArgb(24, 35, 55);
        private readonly Color bleu = Color.FromArgb(37, 99, 235);

        private readonly TextBox txtNom = new();
        private readonly TextBox txtPrenom = new();
        private readonly TextBox txtEmail = new();
        private readonly MaskedTextBox txtTelephone = new();
        private readonly ComboBox cmbSpecialite = new();
        private readonly NumericUpDown numTaux = new();
        private readonly CheckBox chkConfirmer = new();
        private readonly ErrorProvider erreurs = new();

        public string NomSaisi => txtNom.Text.Trim();
        public string PrenomSaisi => txtPrenom.Text.Trim();
        public string EmailSaisi => txtEmail.Text.Trim();
        public string TelephoneSaisi => Regex.Replace(txtTelephone.Text, @"\D", "");
        public Specialite SpecialiteSaisie => (Specialite)cmbSpecialite.SelectedItem!;
        public decimal TauxSaisi => numTaux.Value;

        public FormTechnicienDialog(Technicien? technicien = null)
        {
            Text = technicien == null ? "Nouveau technicien" : "Modifier un technicien";
            Size = new Size(610, 650);
            MinimumSize = new Size(570, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5f);

            erreurs.ContainerControl = this;
            ConstruireFormulaire(technicien);

            if (technicien != null)
                RemplirFormulaire(technicien);
        }

        private void ConstruireFormulaire(Technicien? technicien)
        {
            var entete = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88,
                BackColor = sombre
            };
            Controls.Add(entete);

            entete.Controls.Add(new Label
            {
                Text = technicien == null ? "Créer un profil technicien" : "Mettre à jour le profil",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(25, 17),
                AutoSize = true
            });
            entete.Controls.Add(new Label
            {
                Text = "Les champs marqués * sont obligatoires",
                ForeColor = Color.Gainsboro,
                Location = new Point(27, 52),
                AutoSize = true
            });

            var contenu = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 18, 25, 10),
                AutoScroll = true
            };
            Controls.Add(contenu);
            contenu.BringToFront();
            entete.BringToFront();

            var groupeIdentite = new GroupBox
            {
                Text = "  Informations personnelles  ",
                Location = new Point(22, 18),
                Size = new Size(520, 220),
                ForeColor = sombre,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            contenu.Controls.Add(groupeIdentite);

            AjouterLibelle(groupeIdentite, "Nom *", 22, 35);
            ConfigurerTexte(txtNom, 22, 58, 215);
            groupeIdentite.Controls.Add(txtNom);

            AjouterLibelle(groupeIdentite, "Prénom *", 270, 35);
            ConfigurerTexte(txtPrenom, 270, 58, 215);
            groupeIdentite.Controls.Add(txtPrenom);

            AjouterLibelle(groupeIdentite, "Adresse email *", 22, 105);
            ConfigurerTexte(txtEmail, 22, 128, 463);
            txtEmail.PlaceholderText = "exemple@entreprise.tn";
            groupeIdentite.Controls.Add(txtEmail);

            AjouterLibelle(groupeIdentite, "Téléphone *", 22, 175);
            txtTelephone.Location = new Point(22, 197);
            txtTelephone.Size = new Size(215, 28);
            txtTelephone.Mask = "00 000 000";
            txtTelephone.PromptChar = '_';
            txtTelephone.Font = new Font("Segoe UI", 10);
            groupeIdentite.Controls.Add(txtTelephone);

            var groupeProfessionnel = new GroupBox
            {
                Text = "  Informations professionnelles  ",
                Location = new Point(22, 255),
                Size = new Size(520, 155),
                ForeColor = sombre,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            contenu.Controls.Add(groupeProfessionnel);

            AjouterLibelle(groupeProfessionnel, "Spécialité *", 22, 30);
            cmbSpecialite.Location = new Point(22, 55);
            cmbSpecialite.Size = new Size(215, 30);
            cmbSpecialite.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecialite.Font = new Font("Segoe UI", 10);
            foreach (Specialite specialite in Enum.GetValues(typeof(Specialite)))
                cmbSpecialite.Items.Add(specialite);
            if (cmbSpecialite.Items.Count > 0)
                cmbSpecialite.SelectedIndex = 0;
            groupeProfessionnel.Controls.Add(cmbSpecialite);

            AjouterLibelle(groupeProfessionnel, "Taux horaire (DT/h) *", 270, 30);
            numTaux.Location = new Point(270, 55);
            numTaux.Size = new Size(215, 30);
            numTaux.DecimalPlaces = 2;
            numTaux.Minimum = 0.01m;
            numTaux.Maximum = 10000m;
            numTaux.Increment = 1m;
            numTaux.ThousandsSeparator = true;
            numTaux.Font = new Font("Segoe UI", 10);
            groupeProfessionnel.Controls.Add(numTaux);

            chkConfirmer.Text = "Je confirme l'exactitude des informations saisies.";
            chkConfirmer.Location = new Point(25, 425);
            chkConfirmer.AutoSize = true;
            chkConfirmer.ForeColor = Color.FromArgb(75, 85, 99);
            contenu.Controls.Add(chkConfirmer);

            var btnValider = new Button
            {
                Text = technicien == null ? "Enregistrer le technicien" : "Enregistrer les modifications",
                Location = new Point(22, 470),
                Size = new Size(300, 42),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.Click += (_, _) => ValiderSaisie();
            contenu.Controls.Add(btnValider);

            var btnReinitialiser = new Button
            {
                Text = "Réinitialiser",
                Location = new Point(335, 470),
                Size = new Size(100, 42),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReinitialiser.FlatAppearance.BorderSize = 0;
            btnReinitialiser.Click += (_, _) => Reinitialiser();
            contenu.Controls.Add(btnReinitialiser);

            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(445, 470),
                Size = new Size(75, 42),
                DialogResult = DialogResult.Cancel,
                BackColor = Color.White,
                ForeColor = sombre,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            contenu.Controls.Add(btnAnnuler);

            AcceptButton = btnValider;
            CancelButton = btnAnnuler;
        }

        private static void AjouterLibelle(Control parent, string texte, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = texte,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(75, 85, 99),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            });
        }

        private static void ConfigurerTexte(TextBox champ, int x, int y, int largeur)
        {
            champ.Location = new Point(x, y);
            champ.Size = new Size(largeur, 30);
            champ.Font = new Font("Segoe UI", 10);
            champ.BorderStyle = BorderStyle.FixedSingle;
            champ.MaxLength = 100;
        }

        private void RemplirFormulaire(Technicien technicien)
        {
            txtNom.Text = technicien.Nom;
            txtPrenom.Text = technicien.Prenom;
            txtEmail.Text = technicien.Email;
            string numero = Regex.Replace(technicien.Telephone ?? "", @"\D", "");
            if (numero.Length == 8)
                txtTelephone.Text = numero;
            cmbSpecialite.SelectedItem = technicien.Specialite;
            numTaux.Value = Math.Min(numTaux.Maximum,
                Math.Max(numTaux.Minimum, technicien.TauxHoraire));
            chkConfirmer.Checked = true;
        }

        private void Reinitialiser()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            cmbSpecialite.SelectedIndex = cmbSpecialite.Items.Count > 0 ? 0 : -1;
            numTaux.Value = numTaux.Minimum;
            chkConfirmer.Checked = false;
            erreurs.Clear();
            txtNom.Focus();
        }

        private void ValiderSaisie()
        {
            erreurs.Clear();
            bool valide = true;

            if (!NomValide(txtNom.Text))
            {
                erreurs.SetError(txtNom, "Saisissez un nom d'au moins 2 lettres (lettres, espaces, tirets ou apostrophes).");
                valide = false;
            }

            if (!NomValide(txtPrenom.Text))
            {
                erreurs.SetError(txtPrenom, "Saisissez un prénom d'au moins 2 lettres.");
                valide = false;
            }

            if (!Regex.IsMatch(txtEmail.Text.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            {
                erreurs.SetError(txtEmail, "Saisissez une adresse email valide.");
                valide = false;
            }

            if (TelephoneSaisi.Length != 8)
            {
                erreurs.SetError(txtTelephone, "Le numéro doit contenir exactement 8 chiffres.");
                valide = false;
            }

            if (cmbSpecialite.SelectedIndex < 0)
            {
                erreurs.SetError(cmbSpecialite, "Sélectionnez une spécialité.");
                valide = false;
            }

            if (numTaux.Value <= 0)
            {
                erreurs.SetError(numTaux, "Le taux horaire doit être supérieur à zéro.");
                valide = false;
            }

            if (!chkConfirmer.Checked)
            {
                erreurs.SetError(chkConfirmer, "Veuillez confirmer les informations avant l'enregistrement.");
                valide = false;
            }

            if (!valide)
            {
                MessageBox.Show("Veuillez corriger les champs signalés avant de continuer.",
                    "Vérification des saisies", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private static bool NomValide(string valeur)
        {
            string texte = valeur.Trim();
            if (texte.Length < 2 || texte.Length > 50)
                return false;

            return texte.All(c => char.IsLetter(c) || c == ' ' || c == '-' ||
                                  c == '\'' || c == '’');
        }
    }
}
