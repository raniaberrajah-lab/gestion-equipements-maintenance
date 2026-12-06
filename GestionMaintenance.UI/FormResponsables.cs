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
    public class FormResponsables : UserControl
    {
        private readonly string cheminBD;
        private readonly DataGridView tableau = new();
        private readonly Label lblTotal = new();

        private readonly Color fond = Color.FromArgb(245, 247, 250);
        private readonly Color sombre = Color.FromArgb(24, 35, 55);
        private readonly Color bleu = Color.FromArgb(37, 99, 235);
        private readonly Color vert = Color.FromArgb(22, 163, 74);
        private readonly Color rouge = Color.FromArgb(220, 38, 38);

        public FormResponsables()
        {
            cheminBD = ObtenirCheminBase();

            Dock = DockStyle.Fill;
            BackColor = fond;
            Font = new Font("Segoe UI", 9.5f);

            ConstruireInterface();
            ChargerResponsables();
        }

        private static string ObtenirCheminBase()
        {
            string dossierProjet = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(
                    AppContext.BaseDirectory,
                    "..", "..", "..", ".."));

            return System.IO.Path.Combine(
                dossierProjet,
                "gestion-maintenance.db");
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
            var page = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(28),
                BackColor = fond
            };

            Controls.Add(page);

            page.Controls.Add(new Label
            {
                Text = "Gestion des responsables",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = sombre,
                AutoSize = true,
                Location = new Point(28, 20)
            });

            page.Controls.Add(new Label
            {
                Text = "GÃ©rer les responsables de maintenance et leurs services",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(30, 62)
            });

            var actions = new Panel
            {
                Location = new Point(28, 105),
                Size = new Size(900, 55),
                BackColor = Color.Transparent
            };

            page.Controls.Add(actions);

            var btnAjouter = Bouton(
                "+ Nouveau responsable", 0, 5, 190, vert);

            btnAjouter.Click += (_, _) => AjouterResponsable();
            actions.Controls.Add(btnAjouter);

            var btnModifier = Bouton(
                "Modifier", 205, 5, 115, bleu);

            btnModifier.Click += (_, _) => ModifierResponsable();
            actions.Controls.Add(btnModifier);

            var btnSupprimer = Bouton(
                "Supprimer", 335, 5, 115, rouge);

            btnSupprimer.Click += (_, _) => SupprimerResponsable();
            actions.Controls.Add(btnSupprimer);

            var btnActualiser = Bouton(
                "Actualiser", 465, 5, 115,
                Color.FromArgb(100, 116, 139));

            btnActualiser.Click += (_, _) => ChargerResponsables();
            actions.Controls.Add(btnActualiser);

            lblTotal.Text = "0 responsable";
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(610, 16);
            lblTotal.ForeColor = sombre;
            actions.Controls.Add(lblTotal);

            var carte = new Panel
            {
                Location = new Point(28, 180),
                Size = new Size(900, 400),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            page.Controls.Add(carte);

            tableau.Dock = DockStyle.Fill;
            tableau.BackgroundColor = Color.White;
            tableau.BorderStyle = BorderStyle.None;
            tableau.ReadOnly = true;
            tableau.MultiSelect = false;
            tableau.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            tableau.AllowUserToAddRows = false;
            tableau.AllowUserToDeleteRows = false;
            tableau.RowHeadersVisible = false;
            tableau.AutoGenerateColumns = false;
            tableau.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            tableau.EnableHeadersVisualStyles = false;
            tableau.ColumnHeadersHeight = 42;
            tableau.RowTemplate.Height = 38;

            tableau.ColumnHeadersDefaultCellStyle.BackColor = sombre;
            tableau.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tableau.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            tableau.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            tableau.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(17, 24, 39);

            tableau.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            tableau.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    ModifierResponsable();
            };

            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(LigneResponsable.Id),
                HeaderText = "ID",
                FillWeight = 45
            });

            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(LigneResponsable.NomComplet),
                HeaderText = "Responsable",
                FillWeight = 120
            });

            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(LigneResponsable.Email),
                HeaderText = "Email",
                FillWeight = 150
            });

            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(LigneResponsable.Telephone),
                HeaderText = "TÃ©lÃ©phone",
                FillWeight = 90
            });

            tableau.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(LigneResponsable.Service),
                HeaderText = "Service",
                FillWeight = 110
            });

            carte.Controls.Add(tableau);

            page.Resize += (_, _) =>
            {
                actions.Width = Math.Max(
                    700, page.ClientSize.Width - 56);

                carte.Width = actions.Width;

                carte.Height = Math.Max(
                    260, page.ClientSize.Height - 220);
            };
        }

        private Button Bouton(
            string texte, int x, int y, int largeur, Color couleur)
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
            bouton.FlatAppearance.MouseOverBackColor =
                ControlPaint.Dark(couleur, 0.12f);

            return bouton;
        }

        private void ChargerResponsables()
        {
            try
            {
                using var db = CreerContexte();

                var responsables = db.ResponsablesMaintenance
                    .AsNoTracking()
                    .OrderBy(r => r.Nom)
                    .ThenBy(r => r.Prenom)
                    .ToList();

                var lignes = responsables.Select(r => new LigneResponsable
                {
                    Id = r.Id,
                    NomComplet = r.NomComplet,
                    Email = r.Email,
                    Telephone = r.Telephone,
                    Service = r.Service
                }).ToList();

                tableau.DataSource = lignes;
                lblTotal.Text = $"{lignes.Count} responsable(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible de charger les responsables.\n\n" + ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? IdSelectionne()
        {
            return tableau.CurrentRow?.DataBoundItem
                is LigneResponsable ligne
                ? ligne.Id
                : null;
        }

        private void AjouterResponsable()
        {
            using var dialogue = new FormResponsableDialog();

            if (dialogue.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                using var db = CreerContexte();

                string email = dialogue.EmailSaisi;
                string telephone = dialogue.TelephoneSaisi;

                bool emailExiste = db.Set<Personne>()
                    .Any(p => p.Email.ToLower() == email.ToLower());

                bool telephoneExiste = db.Set<Personne>()
                    .Any(p => p.Telephone == telephone);

                if (emailExiste || telephoneExiste)
                {
                    MessageBox.Show(
                        emailExiste
                            ? "Cette adresse email est dÃ©jÃ  utilisÃ©e."
                            : "Ce numÃ©ro de tÃ©lÃ©phone est dÃ©jÃ  utilisÃ©.",
                        "Doublon",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                int nouvelId = db.Set<Personne>()
                    .Select(p => (int?)p.Id)
                    .Max() ?? 0;

                nouvelId++;

                var responsable = new ResponsableMaintenance(
                    nouvelId,
                    dialogue.NomSaisi,
                    dialogue.PrenomSaisi,
                    email,
                    telephone,
                    dialogue.ServiceSaisi);

                db.ResponsablesMaintenance.Add(responsable);
                db.SaveChanges();

                ChargerResponsables();

                MessageBox.Show(
                    "Le responsable a Ã©tÃ© ajoutÃ© avec succÃ¨s.",
                    "Enregistrement rÃ©ussi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout du responsable.\n\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ModifierResponsable()
        {
            int? id = IdSelectionne();

            if (id == null)
            {
                MessageBox.Show("SÃ©lectionnez un responsable.");
                return;
            }

            try
            {
                using var db = CreerContexte();

                var responsable = db.ResponsablesMaintenance
                    .FirstOrDefault(r => r.Id == id.Value);

                if (responsable == null)
                {
                    MessageBox.Show("Responsable introuvable.");
                    ChargerResponsables();
                    return;
                }

                using var dialogue =
                    new FormResponsableDialog(responsable);

                if (dialogue.ShowDialog(FindForm()) != DialogResult.OK)
                    return;

                string email = dialogue.EmailSaisi;
                string telephone = dialogue.TelephoneSaisi;

                bool emailExiste = db.Set<Personne>().Any(p =>
                    p.Id != id.Value &&
                    p.Email.ToLower() == email.ToLower());

                bool telephoneExiste = db.Set<Personne>().Any(p =>
                    p.Id != id.Value &&
                    p.Telephone == telephone);

                if (emailExiste || telephoneExiste)
                {
                    MessageBox.Show(
                        emailExiste
                            ? "Cette adresse email est dÃ©jÃ  utilisÃ©e."
                            : "Ce numÃ©ro de tÃ©lÃ©phone est dÃ©jÃ  utilisÃ©.",
                        "Doublon",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                responsable.Nom = dialogue.NomSaisi;
                responsable.Prenom = dialogue.PrenomSaisi;
                responsable.Email = email;
                responsable.Telephone = telephone;
                responsable.Service = dialogue.ServiceSaisi;

                db.SaveChanges();
                ChargerResponsables();

                MessageBox.Show(
                    "Responsable modifiÃ© avec succÃ¨s.",
                    "Modification rÃ©ussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la modification.\n\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SupprimerResponsable()
        {
            int? id = IdSelectionne();

            if (id == null)
            {
                MessageBox.Show("SÃ©lectionnez un responsable.");
                return;
            }

            if (MessageBox.Show(
                "Voulez-vous vraiment supprimer ce responsable ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var db = CreerContexte();

                var responsable = db.ResponsablesMaintenance
                    .FirstOrDefault(r => r.Id == id.Value);

                if (responsable == null)
                {
                    ChargerResponsables();
                    return;
                }

                db.ResponsablesMaintenance.Remove(responsable);
                db.SaveChanges();

                ChargerResponsables();

                MessageBox.Show(
                    "Responsable supprimÃ© avec succÃ¨s.",
                    "Suppression rÃ©ussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Suppression impossible : ce responsable est peut-Ãªtre " +
                    "associÃ© Ã  une intervention.",
                    "Suppression refusÃ©e",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression.\n\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private sealed class LigneResponsable
        {
            public int Id { get; set; }
            public string NomComplet { get; set; } = "";
            public string Email { get; set; } = "";
            public string Telephone { get; set; } = "";
            public string Service { get; set; } = "";
        }
    }

    public class FormResponsableDialog : Form
    {
        private readonly TextBox txtNom = new();
        private readonly TextBox txtPrenom = new();
        private readonly TextBox txtEmail = new();
        private readonly MaskedTextBox txtTelephone = new();
        private readonly TextBox txtService = new();
        private readonly CheckBox chkConfirmer = new();

        public string NomSaisi => txtNom.Text.Trim();
        public string PrenomSaisi => txtPrenom.Text.Trim();
        public string EmailSaisi => txtEmail.Text.Trim();

        public string TelephoneSaisi =>
            Regex.Replace(txtTelephone.Text, @"\D", "");

        public string ServiceSaisi => txtService.Text.Trim();

        public FormResponsableDialog(
            ResponsableMaintenance? responsable = null)
        {
            Text = responsable == null
                ? "Nouveau responsable"
                : "Modifier un responsable";

            ClientSize = new Size(544, 635);
            MinimumSize = new Size(540, 650);

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5f);

            ConstruireFormulaire(responsable);

            if (responsable != null)
            {
                txtNom.Text = responsable.Nom;
                txtPrenom.Text = responsable.Prenom;
                txtEmail.Text = responsable.Email;
                txtTelephone.Text = responsable.Telephone;
                txtService.Text = responsable.Service;
                chkConfirmer.Checked = true;
            }
        }

        private void ConstruireFormulaire(
            ResponsableMaintenance? responsable)
        {
            var entete = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(ClientSize.Width, 85),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = Color.FromArgb(24, 35, 55)
            };

            entete.Controls.Add(new Label
            {
                Text = responsable == null
                    ? "CrÃ©er un profil responsable"
                    : "Modifier le profil responsable",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Location = new Point(22, 25),
                AutoSize = true
            });

            var contenu = new Panel
            {
                Location = new Point(0, 85),
                Size = new Size(ClientSize.Width, ClientSize.Height - 85),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                AutoScroll = true,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            Controls.Add(contenu);
            Controls.Add(entete);

            int y = 20;

            AjouterChamp(contenu, "Nom", txtNom, ref y);
            AjouterChamp(contenu, "PrÃ©nom", txtPrenom, ref y);
            AjouterChamp(contenu, "Adresse email", txtEmail, ref y);

            txtTelephone.Mask = "00 000 000";
            txtTelephone.PromptChar = '_';

            AjouterChamp(contenu, "TÃ©lÃ©phone", txtTelephone, ref y);
            AjouterChamp(contenu, "Service", txtService, ref y);

            chkConfirmer.Text =
                "Je confirme l'exactitude des informations saisies.";

            chkConfirmer.Location = new Point(25, y + 5);
            chkConfirmer.AutoSize = true;
            chkConfirmer.ForeColor = Color.FromArgb(24, 35, 55);

            contenu.Controls.Add(chkConfirmer);

            var btnValider = new Button
            {
                Text = "Enregistrer",
                Location = new Point(25, y + 45),
                Size = new Size(210, 42),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.Click += (_, _) => ValiderSaisie();

            contenu.Controls.Add(btnValider);

            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(250, y + 45),
                Size = new Size(120, 42),
                BackColor = Color.FromArgb(220, 225, 232),
                ForeColor = Color.FromArgb(24, 35, 55),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };

            btnAnnuler.FlatAppearance.BorderSize = 0;
            contenu.Controls.Add(btnAnnuler);

            contenu.AutoScrollMinSize =
                new Size(0, y + 110);

            AcceptButton = btnValider;
            CancelButton = btnAnnuler;
        }

        private static void AjouterChamp(
            Control parent,
            string libelle,
            Control champ,
            ref int y)
        {
            var label = new Label
            {
                Text = libelle,
                Location = new Point(25, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(24, 35, 55),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            champ.Location = new Point(25, y + 23);
            champ.Size = new Size(420, 30);
            champ.Font = new Font("Segoe UI", 10);

            if (champ is TextBox txt)
                txt.MaxLength = 100;

            parent.Controls.Add(label);
            parent.Controls.Add(champ);

            y += 70;
        }

        private void ValiderSaisie()
        {
            if (!NomValide(NomSaisi) || !NomValide(PrenomSaisi))
            {
                MessageBox.Show(
                    "Le nom et le prÃ©nom doivent contenir entre " +
                    "2 et 50 caractÃ¨res valides.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(
                EmailSaisi,
                @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            {
                MessageBox.Show(
                    "Adresse email invalide.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (TelephoneSaisi.Length !=8)
            {
                MessageBox.Show(
                    "Le tÃ©lÃ©phone doit contenir exactement 8 chiffres.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (ServiceSaisi.Length < 2)
            {
                MessageBox.Show(
                    "Veuillez saisir un service valide.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!chkConfirmer.Checked)
            {
                MessageBox.Show(
                    "Veuillez confirmer les informations saisies.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private static bool NomValide(string valeur)
        {
            string texte = valeur.Trim();

            return texte.Length >= 2 &&
                   texte.Length <= 50 &&
                   texte.All(c =>
                       char.IsLetter(c) ||
                       c == ' ' ||
                       c == '-' ||
                       c == '\'' ||
                       c == ' ');
        }
    }
}


