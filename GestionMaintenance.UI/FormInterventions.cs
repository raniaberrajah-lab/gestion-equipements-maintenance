#nullable enable

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using GestionMaintenance;
using GestionMaintenance.Data;

namespace GestionMaintenance.UI;

public class FormInterventions : UserControl
{
    private readonly Func<AppDbContext> _creerContexte;

    private readonly DataGridView tableau = new();
    private readonly TextBox recherche = new();
    private readonly ComboBox filtreStatut = new();
    private readonly ComboBox filtreType = new();

    private readonly Label lblTotal = new();
    private readonly Label lblPlanifiees = new();
    private readonly Label lblEnCours = new();
    private readonly Label lblTerminees = new();

    private readonly Color bleu = Color.FromArgb(37, 99, 235);
    private readonly Color fond = Color.FromArgb(245, 247, 250);
    private readonly Color texte = Color.FromArgb(31, 41, 55);

    public FormInterventions(Func<AppDbContext> creerContexte)
    {
        _creerContexte = creerContexte;

        Dock = DockStyle.Fill;
        BackColor = fond;

        CreerInterface();
        ChargerDonnees();
    }

    // =========================================
    // INTERFACE PRINCIPALE
    // =========================================

    private void CreerInterface()
    {
        var principal = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22),
            BackColor = fond,
            AutoScroll = true,
            AutoScrollMinSize = new Size(0, 700)
        };

        Controls.Add(principal);

        var titre = new Label
        {
            Text = "Gestion des interventions",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = texte,
            AutoSize = true,
            Location = new Point(10, 10)
        };

        principal.Controls.Add(titre);

        var sousTitre = new Label
        {
            Text = "Planification, suivi et gestion des opérations de maintenance",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(12, 48)
        };

        principal.Controls.Add(sousTitre);

        CreerStatistiques(principal);
        CreerFiltres(principal);
        CreerBoutons(principal);
        CreerTableau(principal);
    }

    // =========================================
    // STATISTIQUES
    // =========================================

    private void CreerStatistiques(Panel parent)
    {
        var panneau = new FlowLayoutPanel
        {
            Location = new Point(10, 85),
            Size = new Size(1050, 95),
            WrapContents = false,
            BackColor = fond,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        parent.Controls.Add(panneau);

        AjouterCarte(panneau, "Total interventions", lblTotal);
        AjouterCarte(panneau, "Planifiées", lblPlanifiees);
        AjouterCarte(panneau, "En cours", lblEnCours);
        AjouterCarte(panneau, "Terminées", lblTerminees);
    }

    private void AjouterCarte(
        FlowLayoutPanel parent,
        string titre,
        Label valeur)
    {
        var carte = new Panel
        {
            Width = 245,
            Height = 82,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(12)
        };

        var labelTitre = new Label
        {
            Text = titre,
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(12, 10)
        };

        valeur.Text = "0";
        valeur.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        valeur.ForeColor = bleu;
        valeur.AutoSize = true;
        valeur.Location = new Point(12, 33);

        carte.Controls.Add(labelTitre);
        carte.Controls.Add(valeur);

        parent.Controls.Add(carte);
    }

    // =========================================
    // FILTRES
    // =========================================

    private void CreerFiltres(Panel parent)
    {
        var panneau = new Panel
        {
            Location = new Point(10, 195),
            Size = new Size(1050, 45),
            BackColor = fond,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        parent.Controls.Add(panneau);

        recherche.Location = new Point(0, 5);
        recherche.Size = new Size(280, 30);
        recherche.Font = new Font("Segoe UI", 9);
        recherche.PlaceholderText = "Rechercher une intervention...";
        recherche.TextChanged += (_, _) => ChargerDonnees();

        panneau.Controls.Add(recherche);

        filtreStatut.Location = new Point(300, 5);
        filtreStatut.Size = new Size(180, 30);
        filtreStatut.DropDownStyle = ComboBoxStyle.DropDownList;

        filtreStatut.Items.AddRange(new object[]
        {
            "Tous les statuts",
            "Planifiee",
            "EnCours",
            "Terminee",
            "Annulee"
        });

        filtreStatut.SelectedIndex = 0;
        filtreStatut.SelectedIndexChanged += (_, _) => ChargerDonnees();

        panneau.Controls.Add(filtreStatut);

        filtreType.Location = new Point(495, 5);
        filtreType.Size = new Size(180, 30);
        filtreType.DropDownStyle = ComboBoxStyle.DropDownList;

        filtreType.Items.AddRange(new object[]
        {
            "Tous les types",
            "Préventive",
            "Corrective"
        });

        filtreType.SelectedIndex = 0;
        filtreType.SelectedIndexChanged += (_, _) => ChargerDonnees();

        panneau.Controls.Add(filtreType);
    }

    // =========================================
    // BOUTONS
    // =========================================

    private void CreerBoutons(Panel parent)
    {
        var panneau = new FlowLayoutPanel
        {
            Location = new Point(10, 250),
            Size = new Size(1050, 45),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            WrapContents = false,
            BackColor = fond
        };

        parent.Controls.Add(panneau);

        AjouterBouton(panneau, "+ Ajouter", bleu, AjouterIntervention);

        AjouterBouton(
            panneau,
            "Modifier",
            Color.FromArgb(71, 85, 105),
            ModifierIntervention);

        AjouterBouton(
            panneau,
            "Supprimer",
            Color.FromArgb(220, 38, 38),
            SupprimerIntervention);

        AjouterBouton(
            panneau,
            "Démarrer",
            Color.FromArgb(22, 163, 74),
            DemarrerIntervention);

        AjouterBouton(
            panneau,
            "Clôturer",
            Color.FromArgb(14, 116, 144),
            CloturerIntervention);

        AjouterBouton(
            panneau,
            "Annuler",
            Color.FromArgb(100, 116, 139),
            AnnulerIntervention);

        AjouterBouton(
            panneau,
            "Pièces",
            Color.FromArgb(147, 51, 234),
            AjouterPiece);
    }

    private void AjouterBouton(
        FlowLayoutPanel parent,
        string titre,
        Color couleur,
        Action action)
    {
        var bouton = new Button
        {
            Text = titre,
            Width = 135,
            Height = 36,
            BackColor = couleur,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Margin = new Padding(0, 0, 8, 0),
            Cursor = Cursors.Hand
        };

        bouton.FlatAppearance.BorderSize = 0;
        bouton.Click += (_, _) => action();

        parent.Controls.Add(bouton);
    }

    // =========================================
    // TABLEAU
    // =========================================

    private void CreerTableau(Panel parent)
    {
        tableau.Location = new Point(10, 305);
        tableau.Size = new Size(1050, 350);

        tableau.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Bottom |
            AnchorStyles.Left |
            AnchorStyles.Right;

        tableau.BackgroundColor = Color.White;
        tableau.BorderStyle = BorderStyle.None;
        tableau.AutoGenerateColumns = false;
        tableau.AllowUserToAddRows = false;
        tableau.AllowUserToDeleteRows = false;
        tableau.ReadOnly = true;
        tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tableau.MultiSelect = false;
        tableau.RowHeadersVisible = false;
        tableau.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tableau.EnableHeadersVisualStyles = false;

        tableau.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(30, 41, 59);

        tableau.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

        tableau.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9, FontStyle.Bold);

        tableau.DefaultCellStyle.Font = new Font("Segoe UI", 9);
        tableau.RowTemplate.Height = 35;

        AjouterColonne("Type", "TypeIntervention");
        AjouterColonne("Description", "Description");
        AjouterColonne("Priorité", "Priorite");
        AjouterColonne("Statut", "Statut");
        AjouterColonne("Date prévue", "DatePlanifiee");
        AjouterColonne("Durée (h)", "DureePrevueHeures");

        var cout = new DataGridViewTextBoxColumn
        {
            Name = "Cout",
            HeaderText = "Coût estimé (DT)",
            FillWeight = 110
        };

        tableau.Columns.Add(cout);

        tableau.CellFormatting += Tableau_CellFormatting;

        parent.Controls.Add(tableau);
    }

    private void AjouterColonne(string titre, string propriete)
    {
        tableau.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = titre,
            DataPropertyName = propriete,
            Name = propriete,
            FillWeight = 110
        });
    }

    private void Tableau_CellFormatting(
        object? sender,
        DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (tableau.Rows[e.RowIndex].DataBoundItem
            is not Intervention intervention)
            return;

        string nomColonne = tableau.Columns[e.ColumnIndex].Name;

        if (nomColonne == "Cout")
        {
            e.Value = $"{intervention.CoutEstime:N2} DT";
            e.FormattingApplied = true;
        }

        if (nomColonne == "Statut")
        {
            e.CellStyle.ForeColor = intervention.Statut switch
            {
                StatutIntervention.Terminee => Color.Green,
                StatutIntervention.EnCours => bleu,
                StatutIntervention.Annulee => Color.Red,
                _ => Color.DarkOrange
            };

            e.CellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
        }
    }

    // =========================================
    // CHARGEMENT DES DONNEES
    // =========================================

    private void ChargerDonnees()
    {
        try
        {
            using var db = _creerContexte();

            var interventions = db.Interventions
                .Include(i => i.Equipement)
                .Include(i => i.Technicien)
                .Include(i => i.PlanifieePar)
                .ToList();

            lblTotal.Text = interventions.Count.ToString();

            lblPlanifiees.Text = interventions.Count(
                i => i.Statut == StatutIntervention.Planifiee
            ).ToString();

            lblEnCours.Text = interventions.Count(
                i => i.Statut == StatutIntervention.EnCours
            ).ToString();

            lblTerminees.Text = interventions.Count(
                i => i.Statut == StatutIntervention.Terminee
            ).ToString();

            var resultat = interventions.AsEnumerable();

            if (filtreStatut.SelectedIndex > 0)
            {
                string statut = filtreStatut.SelectedItem!.ToString()!;

                resultat = resultat.Where(
                    i => i.Statut.ToString() == statut);
            }

            if (filtreType.SelectedIndex > 0)
            {
                string type = filtreType.SelectedItem!.ToString()!;

                resultat = resultat.Where(
                    i => i.TypeIntervention == type);
            }

            if (!string.IsNullOrWhiteSpace(recherche.Text))
            {
                string terme = recherche.Text.Trim();

                resultat = resultat.Where(i =>
                    (i.Description?.Contains(
                        terme,
                        StringComparison.OrdinalIgnoreCase) ?? false)
                    ||
                    (i.Equipement?.Designation?.Contains(
                        terme,
                        StringComparison.OrdinalIgnoreCase) ?? false)
                    ||
                    (i.Technicien?.NomComplet?.Contains(
                        terme,
                        StringComparison.OrdinalIgnoreCase) ?? false));
            }

            tableau.DataSource = resultat.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erreur de chargement des interventions :\n" + ex.Message,
                "Gestion des interventions",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================
    // INTERVENTION SELECTIONNEE
    // =========================================

    private Intervention? SelectionnerIntervention()
    {
        return tableau.CurrentRow?.DataBoundItem as Intervention;
    }

    // =========================================
    // AJOUTER
    // =========================================

    private void AjouterIntervention()
    {
        using var db = _creerContexte();

        var equipements = db.Equipements
            .OrderBy(e => e.Designation)
            .ToList();

        var techniciens = db.Techniciens
            .OrderBy(t => t.Nom)
            .ToList();

        var responsables = db.ResponsablesMaintenance
            .OrderBy(r => r.Nom)
            .ToList();

        if (!equipements.Any() ||
            !techniciens.Any() ||
            !responsables.Any())
        {
            MessageBox.Show(
                "Il faut au moins un équipement, un technicien et un responsable de maintenance.",
                "Informations manquantes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        using var dialog = new InterventionDialog(
            equipements,
            techniciens,
            responsables);

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var result = dialog.CreerIntervention();

            db.Interventions.Add(result);
            db.SaveChanges();

            ChargerDonnees();

            MessageBox.Show(
                "Intervention créée avec succès.",
                "Succès",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Impossible de créer l'intervention :\n" + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================
    // MODIFIER
    // =========================================

    private void ModifierIntervention()
    {
        var selection = SelectionnerIntervention();

        if (selection == null)
        {
            MessageBox.Show("Sélectionne une intervention.");
            return;
        }

        if (selection.Statut != StatutIntervention.Planifiee)
        {
            MessageBox.Show(
                "Seules les interventions planifiées peuvent être modifiées.");

            return;
        }

        using var db = _creerContexte();

        var intervention = db.Interventions
            .FirstOrDefault(i => i.Id == selection.Id);

        if (intervention == null)
            return;

        using var dialog = new ModificationInterventionDialog(
            intervention.Description,
            intervention.Priorite);

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        intervention.Description = dialog.Description;
        intervention.Priorite = dialog.Priorite;

        try
        {
            db.SaveChanges();
            ChargerDonnees();

            MessageBox.Show("Intervention modifiée avec succès.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur de modification");
        }
    }

    // =========================================
    // SUPPRIMER
    // =========================================

    private void SupprimerIntervention()
    {
        var selection = SelectionnerIntervention();

        if (selection == null)
        {
            MessageBox.Show("Sélectionne une intervention.");
            return;
        }

        if (selection.Statut != StatutIntervention.Planifiee &&
            selection.Statut != StatutIntervention.Annulee)
        {
            MessageBox.Show(
                "Impossible de supprimer une intervention en cours ou terminée.");

            return;
        }

        var confirmation = MessageBox.Show(
            "Confirmer la suppression de cette intervention ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
            return;

        try
        {
            using var db = _creerContexte();

            var intervention = db.Interventions
                .Include("_pieces")
                .FirstOrDefault(i => i.Id == selection.Id);

            if (intervention == null)
                return;

            if (intervention.Pieces.Count > 0)
            {
                MessageBox.Show(
                    "Cette intervention contient des pièces consommées. Elle ne peut pas être supprimée directement.");

                return;
            }

            db.Interventions.Remove(intervention);
            db.SaveChanges();

            ChargerDonnees();

            MessageBox.Show("Intervention supprimée avec succès.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erreur de suppression :\n" + ex.Message);
        }
    }

    // =========================================
    // DEMARRER
    // =========================================

    private void DemarrerIntervention()
    {
        ChangerStatut(
            i => i.Demarrer(DateTime.Now),
            "Intervention démarrée.");
    }

    // =========================================
    // CLOTURER
    // =========================================

    private void CloturerIntervention()
    {
        ChangerStatut(
            i => i.Cloturer(DateTime.Now),
            "Intervention clôturée.");
    }

    // =========================================
    // ANNULER
    // =========================================

    private void AnnulerIntervention()
    {
        var confirmation = MessageBox.Show(
            "Confirmer l'annulation de cette intervention ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmation != DialogResult.Yes)
            return;

        ChangerStatut(
            i => i.Annuler(),
            "Intervention annulée.");
    }

    private void ChangerStatut(
        Action<Intervention> operation,
        string message)
    {
        var selection = SelectionnerIntervention();

        if (selection == null)
        {
            MessageBox.Show("Sélectionne une intervention.");
            return;
        }

        try
        {
            using var db = _creerContexte();

            var intervention = db.Interventions
                .Include(i => i.Equipement)
                .Include(i => i.Technicien)
                .FirstOrDefault(i => i.Id == selection.Id);

            if (intervention == null)
                return;

            operation(intervention);

            db.SaveChanges();

            ChargerDonnees();

            MessageBox.Show(message);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Opération impossible :\n" + ex.Message,
                "Règle métier",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // =========================================
    // CONSOMMATION DE PIECES
    // =========================================

    private void AjouterPiece()
    {
        var selection = SelectionnerIntervention();

        if (selection == null)
        {
            MessageBox.Show("Sélectionne une intervention.");
            return;
        }

        if (selection.Statut != StatutIntervention.EnCours)
        {
            MessageBox.Show(
                "Les pièces peuvent être ajoutées uniquement pendant une intervention en cours.");

            return;
        }

        using var db = _creerContexte();

        var intervention = db.Interventions
            .Include("_pieces")
            .FirstOrDefault(i => i.Id == selection.Id);

        if (intervention == null)
            return;

        var pieces = db.PiecesDetachees
            .OrderBy(p => p.Designation)
            .ToList();

        if (!pieces.Any())
        {
            MessageBox.Show("Aucune pièce détachée disponible.");
            return;
        }

        using var dialog = new PieceInterventionDialog(pieces);

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var piece = db.PiecesDetachees
                .First(p => p.Id == dialog.Piece!.Id);

            intervention.AjouterPiece(piece, dialog.Quantite);

            db.SaveChanges();

            ChargerDonnees();

            MessageBox.Show(
                "Pièce ajoutée et stock mis à jour.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Impossible d'ajouter la pièce :\n" + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}

// =============================================
// FORMULAIRE DE CREATION
// =============================================

internal class InterventionDialog : Form
{
    private readonly ComboBox type = new();
    private readonly ComboBox equipement = new();
    private readonly ComboBox technicien = new();
    private readonly ComboBox responsable = new();
    private readonly ComboBox priorite = new();

    private readonly TextBox description = new();
    private readonly TextBox cause = new();

    private readonly DateTimePicker date = new();
    private readonly NumericUpDown duree = new();
    private readonly NumericUpDown periodicite = new();
    private readonly NumericUpDown coutArret = new();

    public InterventionDialog(
        System.Collections.Generic.List<Equipement> equipements,
        System.Collections.Generic.List<Technicien> techniciens,
        System.Collections.Generic.List<ResponsableMaintenance> responsables)
    {
        Text = "Nouvelle intervention";
        Size = new Size(520, 650);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(18),
            AutoScroll = true
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 155));

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        Controls.Add(layout);

        ConfigurerCombo(type, new[] { "Préventive", "Corrective" });

        ConfigurerCombo(
            priorite,
            Enum.GetNames<PrioriteIntervention>());

        equipement.DataSource = equipements;
        equipement.DisplayMember = nameof(Equipement.Designation);

        technicien.DataSource = techniciens;
        technicien.DisplayMember = nameof(Technicien.NomComplet);

        responsable.DataSource = responsables;
        responsable.DisplayMember =
            nameof(ResponsableMaintenance.NomComplet);

        description.Multiline = true;
        description.Height = 65;

        cause.Multiline = true;
        cause.Height = 55;

        date.Format = DateTimePickerFormat.Custom;
        date.CustomFormat = "dd/MM/yyyy HH:mm";
        date.ShowUpDown = true;
        date.Value = DateTime.Now.AddHours(1);

        duree.Minimum = 0.5m;
        duree.Maximum = 500;
        duree.DecimalPlaces = 1;
        duree.Value = 2;

        periodicite.Minimum = 1;
        periodicite.Maximum = 3650;
        periodicite.Value = 30;

        coutArret.Minimum = 0;
        coutArret.Maximum = 100000;
        coutArret.DecimalPlaces = 2;

        AjouterChamp(layout, "Type", type);
        AjouterChamp(layout, "Équipement", equipement);
        AjouterChamp(layout, "Technicien", technicien);
        AjouterChamp(layout, "Responsable", responsable);
        AjouterChamp(layout, "Priorité", priorite);
        AjouterChamp(layout, "Description", description);
        AjouterChamp(layout, "Date planifiée", date);
        AjouterChamp(layout, "Durée prévue (h)", duree);
        AjouterChamp(layout, "Périodicité (jours)", periodicite);
        AjouterChamp(layout, "Cause de panne", cause);
        AjouterChamp(layout, "Coût arrêt (DT/h)", coutArret);

        type.SelectedIndexChanged += (_, _) => ActualiserChamps();

        var bouton = new Button
        {
            Text = "Créer l'intervention",
            Height = 38,
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        bouton.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(description.Text))
            {
                MessageBox.Show("La description est obligatoire.");
                return;
            }

            if (type.SelectedItem?.ToString() == "Corrective" &&
                string.IsNullOrWhiteSpace(cause.Text))
            {
                MessageBox.Show("La cause de panne est obligatoire.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        AjouterChamp(layout, "", bouton);

        type.SelectedIndex = 0;
        priorite.SelectedIndex = 1;

        ActualiserChamps();
    }

    private void ConfigurerCombo(
        ComboBox combo,
        string[] valeurs)
    {
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Items.AddRange(valeurs);
    }

    private void AjouterChamp(
        TableLayoutPanel layout,
        string titre,
        Control controle)
    {
        int ligne = layout.RowCount++;

        layout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        var label = new Label
        {
            Text = titre,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Padding = new Padding(0, 8, 0, 0)
        };

        controle.Dock = DockStyle.Fill;
        controle.Margin = new Padding(3, 5, 3, 5);

        layout.Controls.Add(label, 0, ligne);
        layout.Controls.Add(controle, 1, ligne);
    }

    private void ActualiserChamps()
    {
        bool preventive =
            type.SelectedItem?.ToString() == "Préventive";

        periodicite.Enabled = preventive;
        cause.Enabled = !preventive;
        coutArret.Enabled = !preventive;
    }

    public Intervention CreerIntervention()
    {
        var eq = (Equipement)equipement.SelectedItem!;
        var tech = (Technicien)technicien.SelectedItem!;
        var resp = (ResponsableMaintenance)responsable.SelectedItem!;

        var niveau = Enum.Parse<PrioriteIntervention>(
            priorite.SelectedItem!.ToString()!);

        if (type.SelectedItem?.ToString() == "Préventive")
        {
            return new InterventionPreventive(
                0,
                eq,
                tech,
                resp,
                date.Value,
                (double)duree.Value,
                niveau,
                description.Text.Trim(),
                (int)periodicite.Value);
        }

        return new InterventionCorrective(
            0,
            eq,
            tech,
            resp,
            date.Value,
            (double)duree.Value,
            niveau,
            description.Text.Trim(),
            cause.Text.Trim(),
            coutArret.Value);
    }
}

// =============================================
// MODIFICATION SIMPLE
// =============================================

internal class ModificationInterventionDialog : Form
{
    private readonly TextBox description = new();
    private readonly ComboBox priorite = new();

    public string Description => description.Text.Trim();

    public PrioriteIntervention Priorite =>
        Enum.Parse<PrioriteIntervention>(
            priorite.SelectedItem!.ToString()!);

    public ModificationInterventionDialog(
        string descriptionInitiale,
        PrioriteIntervention prioriteInitiale)
    {
        Text = "Modifier l'intervention";
        Size = new Size(420, 250);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15),
            ColumnCount = 2
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 100));

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        Controls.Add(layout);

        description.Text = descriptionInitiale;
        description.Dock = DockStyle.Fill;

        priorite.DropDownStyle = ComboBoxStyle.DropDownList;
        priorite.Items.AddRange(
            Enum.GetNames<PrioriteIntervention>());

        priorite.SelectedItem = prioriteInitiale.ToString();

        Ajouter(layout, "Description", description);
        Ajouter(layout, "Priorité", priorite);

        var bouton = new Button
        {
            Text = "Enregistrer",
            Dock = DockStyle.Fill,
            Height = 35,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White
        };

        bouton.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(Description))
            {
                MessageBox.Show("Description obligatoire.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        Ajouter(layout, "", bouton);
    }

    private void Ajouter(
        TableLayoutPanel layout,
        string titre,
        Control controle)
    {
        int ligne = layout.RowCount++;

        layout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(new Label
        {
            Text = titre,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        }, 0, ligne);

        controle.Dock = DockStyle.Fill;

        layout.Controls.Add(controle, 1, ligne);
    }
}

// =============================================
// CONSOMMATION DE PIECES
// =============================================

internal class PieceInterventionDialog : Form
{
    private readonly ComboBox pieces = new();
    private readonly NumericUpDown quantite = new();

    public PieceDetachee? Piece =>
        pieces.SelectedItem as PieceDetachee;

    public int Quantite => (int)quantite.Value;

    public PieceInterventionDialog(
        System.Collections.Generic.List<PieceDetachee> liste)
    {
        Text = "Consommation de pièces";
        Size = new Size(420, 190);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15),
            ColumnCount = 2
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 100));

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        Controls.Add(layout);

        pieces.DataSource = liste;
        pieces.DisplayMember = nameof(PieceDetachee.Designation);
        pieces.DropDownStyle = ComboBoxStyle.DropDownList;

        quantite.Minimum = 1;
        quantite.Maximum = 100000;
        quantite.Value = 1;

        Ajouter(layout, "Pièce", pieces);
        Ajouter(layout, "Quantité", quantite);

        var bouton = new Button
        {
            Text = "Confirmer",
            Dock = DockStyle.Fill,
            Height = 35,
            BackColor = Color.FromArgb(147, 51, 234),
            ForeColor = Color.White
        };

        bouton.Click += (_, _) =>
        {
            if (Piece == null)
                return;

            DialogResult = DialogResult.OK;
            Close();
        };

        Ajouter(layout, "", bouton);
    }

    private void Ajouter(
        TableLayoutPanel layout,
        string titre,
        Control controle)
    {
        int ligne = layout.RowCount++;

        layout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(new Label
        {
            Text = titre,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        }, 0, ligne);

        controle.Dock = DockStyle.Fill;

        layout.Controls.Add(controle, 1, ligne);
    }
}