using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using GestionMaintenance;
using GestionMaintenance.Data;

namespace GestionMaintenance.UI;

public class FormPiecesDetachees : UserControl
{
    private readonly Func<AppDbContext> creerContexte;

    private readonly DataGridView tableau = new();
    private readonly TextBox recherche = new();

    private readonly Label lblTotal = new();
    private readonly Label lblValeur = new();
    private readonly Label lblAlerte = new();
    private readonly Label lblRupture = new();

    private List<PieceDetachee> pieces = new();

    private readonly Color sombre = Color.FromArgb(24, 35, 55);
    private readonly Color bleu = Color.FromArgb(37, 99, 235);
    private readonly Color fond = Color.FromArgb(245, 247, 250);

    public FormPiecesDetachees(Func<AppDbContext> creerContexte)
    {
        this.creerContexte = creerContexte;

        Dock = DockStyle.Fill;
        BackColor = fond;
        Font = new Font("Segoe UI", 9);

        CreerInterface();
        ChargerPieces();
    }

    // =========================================
    // INTERFACE
    // =========================================

    private void CreerInterface()
    {
        Panel haut = new Panel
        {
            Dock = DockStyle.Top,
            Height = 245,
            BackColor = fond
        };

        Label titre = new Label
        {
            Text = "Gestion des pièces détachées",
            Location = new Point(30, 20),
            AutoSize = true,
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = sombre
        };

        Label sousTitre = new Label
        {
            Text = "Gestion des références, des approvisionnements et du stock",
            Location = new Point(33, 62),
            AutoSize = true,
            ForeColor = Color.Gray
        };

        haut.Controls.Add(titre);
        haut.Controls.Add(sousTitre);

        // Cartes statistiques

        FlowLayoutPanel cartes = new FlowLayoutPanel
        {
            Location = new Point(30, 95),
            Size = new Size(900, 85),
            WrapContents = false,
            BackColor = fond
        };

        cartes.Controls.Add(CreerCarte("Total des pièces", lblTotal,
            bleu));

        cartes.Controls.Add(CreerCarte("Valeur du stock", lblValeur,
            Color.FromArgb(22, 163, 74)));

        cartes.Controls.Add(CreerCarte("Stock faible", lblAlerte,
            Color.FromArgb(217, 119, 6)));

        cartes.Controls.Add(CreerCarte("Rupture de stock", lblRupture,
            Color.FromArgb(220, 38, 38)));

        haut.Controls.Add(cartes);

        // Barre de recherche

        recherche.Location = new Point(30, 195);
        recherche.Size = new Size(245, 35);
        recherche.PlaceholderText = "Rechercher une pièce...";
        recherche.Font = new Font("Segoe UI", 10);

        recherche.TextChanged += (s, e) => ActualiserTableau();

        haut.Controls.Add(recherche);

        // Boutons

        int x = 290;

        AjouterBouton(haut, "Ajouter", x,
            Color.FromArgb(22, 163, 74), AjouterPiece);

        x += 115;

        AjouterBouton(haut, "Modifier", x,
            bleu, ModifierPiece);

        x += 115;

        AjouterBouton(haut, "Supprimer", x,
            Color.FromArgb(220, 38, 38), SupprimerPiece);

        x += 125;

        AjouterBouton(haut, "Approvisionner", x,
            Color.FromArgb(13, 148, 136), Approvisionner);

        x += 145;

        AjouterBouton(haut, "Retirer", x,
            Color.FromArgb(217, 119, 6), RetirerStock);

        // Tableau

        tableau.Dock = DockStyle.Fill;
        tableau.BackgroundColor = Color.White;
        tableau.BorderStyle = BorderStyle.None;
        tableau.ReadOnly = true;
        tableau.AllowUserToAddRows = false;
        tableau.AllowUserToDeleteRows = false;
        tableau.MultiSelect = false;
        tableau.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        tableau.AutoGenerateColumns = false;
        tableau.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tableau.RowHeadersVisible = false;
        tableau.EnableHeadersVisualStyles = false;

        tableau.ColumnHeadersDefaultCellStyle.BackColor = sombre;
        tableau.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tableau.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9, FontStyle.Bold);

        tableau.ColumnHeadersHeight = 42;
        tableau.RowTemplate.Height = 38;

        tableau.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(219, 234, 254);

        tableau.DefaultCellStyle.SelectionForeColor = Color.Black;

        AjouterColonne("Reference", "Référence");
        AjouterColonne("Designation", "Désignation");
        AjouterColonne("PrixUnitaire", "Prix unitaire (DT)");
        AjouterColonne("Stock", "Stock disponible");
        AjouterColonne("SeuilAlerte", "Seuil d'alerte");

        tableau.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Etat",
            HeaderText = "État du stock",
            FillWeight = 90
        });

        tableau.CellFormatting += Tableau_CellFormatting;

        Controls.Add(tableau);
        Controls.Add(haut);

        tableau.BringToFront();
    }

    private Panel CreerCarte(
        string titre,
        Label valeur,
        Color couleur)
    {
        Panel carte = new Panel
        {
            Size = new Size(205, 80),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 15, 0),
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblTitre = new Label
        {
            Text = titre,
            Location = new Point(12, 10),
            AutoSize = true,
            ForeColor = Color.Gray
        };

        valeur.Text = "0";
        valeur.Location = new Point(12, 35);
        valeur.AutoSize = true;
        valeur.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        valeur.ForeColor = couleur;

        carte.Controls.Add(lblTitre);
        carte.Controls.Add(valeur);

        return carte;
    }

    private void AjouterBouton(
        Control parent,
        string texte,
        int x,
        Color couleur,
        Action action)
    {
        Button bouton = new Button
        {
            Text = texte,
            Location = new Point(x, 193),
            Size = new Size(108, 38),
            BackColor = couleur,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        bouton.FlatAppearance.BorderSize = 0;
        bouton.Click += (s, e) => action();

        parent.Controls.Add(bouton);
    }

    private void AjouterColonne(string propriete, string titre)
    {
        tableau.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = propriete,
            DataPropertyName = propriete,
            HeaderText = titre
        });
    }

    // =========================================
    // CHARGEMENT ET ACTUALISATION
    // =========================================

    private void ChargerPieces()
    {
        try
        {
            using var db = creerContexte();

            pieces = db.PiecesDetachees
                .AsNoTracking()
                .OrderBy(p => p.Reference)
                .ToList();

            ActualiserTableau();
            ActualiserStatistiques();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erreur de chargement des pièces :\n" + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ActualiserTableau()
    {
        string terme = recherche.Text.Trim();

        var resultat = pieces
            .Where(p =>
                p.Reference.Contains(
                    terme, StringComparison.OrdinalIgnoreCase) ||
                p.Designation.Contains(
                    terme, StringComparison.OrdinalIgnoreCase))
            .ToList();

        tableau.DataSource = null;
        tableau.DataSource = resultat;

        if (tableau.Columns.Contains("PrixUnitaire"))
            tableau.Columns["PrixUnitaire"].DefaultCellStyle.Format = "N2";
    }

    private void ActualiserStatistiques()
    {
        lblTotal.Text = pieces.Count.ToString();

        decimal valeur = pieces.Sum(
            p => p.PrixUnitaire * p.Stock);

        lblValeur.Text = valeur.ToString("N2") + " DT";

        lblAlerte.Text = pieces.Count(
            p => p.Stock > 0 && p.EstEnAlerte).ToString();

        lblRupture.Text = pieces.Count(
            p => p.Stock == 0).ToString();
    }

    private void Tableau_CellFormatting(
        object? sender,
        DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 ||
            tableau.Rows[e.RowIndex].DataBoundItem is not PieceDetachee p)
            return;

        if (tableau.Columns[e.ColumnIndex].Name == "Etat")
        {
            if (p.Stock == 0)
            {
                e.Value = "Rupture";
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.BackColor = Color.FromArgb(220, 38, 38);
            }
            else if (p.EstEnAlerte)
            {
                e.Value = "Stock faible";
                e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
            }
            else
            {
                e.Value = "Disponible";
                e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
            }

            e.FormattingApplied = true;
        }
    }

    private PieceDetachee? ObtenirSelection()
    {
        return tableau.CurrentRow?.DataBoundItem as PieceDetachee;
    }

    // =========================================
    // AJOUTER
    // =========================================

    private void AjouterPiece()
    {
        using var formulaire = new FormPieceDialog();

        if (formulaire.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            using var db = creerContexte();

            var piece = new PieceDetachee(
                0,
                formulaire.ReferenceSaisie,
                formulaire.DesignationSaisie,
                formulaire.PrixSaisie,
                formulaire.StockSaisie,
                formulaire.SeuilSaisie);

            db.PiecesDetachees.Add(piece);
            db.SaveChanges();

            ChargerPieces();

            MessageBox.Show(
                "Pièce ajoutée avec succès !",
                "Succès",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erreur lors de l'ajout :\n" + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================
    // MODIFIER
    // =========================================

    private void ModifierPiece()
    {
        var selection = ObtenirSelection();

        if (selection == null)
        {
            MessageBox.Show("Sélectionnez une pièce.");
            return;
        }

        try
        {
            using var db = creerContexte();

            var piece = db.PiecesDetachees
                .FirstOrDefault(p => p.Id == selection.Id);

            if (piece == null)
            {
                ChargerPieces();
                MessageBox.Show("Pièce introuvable.");
                return;
            }

            using var formulaire = new FormPieceDialog(piece);

            if (formulaire.ShowDialog(this) != DialogResult.OK)
                return;

            piece.Designation = formulaire.DesignationSaisie;
            piece.PrixUnitaire = formulaire.PrixSaisie;
            piece.SeuilAlerte = formulaire.SeuilSaisie;

            db.SaveChanges();

            ChargerPieces();

            MessageBox.Show(
                "Pièce modifiée avec succès !",
                "Succès",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erreur de modification :\n" + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================
    // SUPPRIMER
    // =========================================

    private void SupprimerPiece()
    {
        var selection = ObtenirSelection();

        if (selection == null)
        {
            MessageBox.Show("Sélectionnez une pièce.");
            return;
        }

        var confirmation = MessageBox.Show(
            $"Voulez-vous supprimer la pièce {selection.Reference} ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
            return;

        try
        {
            using var db = creerContexte();

            var piece = db.PiecesDetachees
                .FirstOrDefault(p => p.Id == selection.Id);

            if (piece == null)
            {
                ChargerPieces();
                MessageBox.Show("Pièce introuvable.");
                return;
            }

            db.PiecesDetachees.Remove(piece);
            db.SaveChanges();

            ChargerPieces();

            MessageBox.Show("Pièce supprimée avec succès !");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erreur de suppression :\n" + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================
    // APPROVISIONNEMENT
    // =========================================

    private void Approvisionner()
    {
        ModifierStock(true);
    }

    // =========================================
    // RETRAIT
    // =========================================

    private void RetirerStock()
    {
        ModifierStock(false);
    }

    private void ModifierStock(bool approvisionnement)
    {
        var selection = ObtenirSelection();

        if (selection == null)
        {
            MessageBox.Show("Sélectionnez une pièce.");
            return;
        }

        using var formulaire = new FormQuantite(
            approvisionnement ? "Approvisionnement" : "Retrait du stock");

        if (formulaire.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            using var db = creerContexte();

            var piece = db.PiecesDetachees
                .FirstOrDefault(p => p.Id == selection.Id);

            if (piece == null)
            {
                ChargerPieces();
                MessageBox.Show("Pièce introuvable.");
                return;
            }

            if (approvisionnement)
                piece.Approvisionner(formulaire.Quantite);
            else
                piece.Retirer(formulaire.Quantite);

            db.SaveChanges();

            ChargerPieces();

            MessageBox.Show(
                approvisionnement
                    ? "Approvisionnement effectué avec succès !"
                    : "Retrait effectué avec succès !",
                "Gestion du stock",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Opération impossible :\n" + ex.Message,
                "Gestion du stock",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}

// =========================================
// FORMULAIRE AJOUT / MODIFICATION
// =========================================

internal class FormPieceDialog : Form
{
    private readonly TextBox reference = new();
    private readonly TextBox designation = new();

    private readonly NumericUpDown prix = new();
    private readonly NumericUpDown stock = new();
    private readonly NumericUpDown seuil = new();

    public string ReferenceSaisie => reference.Text.Trim();
    public string DesignationSaisie => designation.Text.Trim();
    public decimal PrixSaisie => prix.Value;
    public int StockSaisie => (int)stock.Value;
    public int SeuilSaisie => (int)seuil.Value;

    public FormPieceDialog(PieceDetachee? piece = null)
    {
        Text = piece == null ? "Ajouter une pièce" : "Modifier une pièce";
        Size = new Size(480, 470);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        Label titre = new Label
        {
            Text = Text,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            Location = new Point(25, 20),
            AutoSize = true,
            ForeColor = Color.FromArgb(24, 35, 55)
        };

        Controls.Add(titre);

        AjouterChamp("Référence", reference, 75);
        AjouterChamp("Désignation", designation, 135);

        ConfigurerNombre(prix, 1000000, 2);
        ConfigurerNombre(stock, 1000000, 0);
        ConfigurerNombre(seuil, 1000000, 0);

        AjouterChamp("Prix unitaire (DT)", prix, 195);
        AjouterChamp("Stock initial", stock, 255);
        AjouterChamp("Seuil d'alerte", seuil, 315);

        if (piece != null)
        {
            reference.Text = piece.Reference;
            reference.ReadOnly = true;

            designation.Text = piece.Designation;
            prix.Value = piece.PrixUnitaire;
            stock.Value = piece.Stock;
            stock.Enabled = false;
            seuil.Value = piece.SeuilAlerte;
        }

        Button enregistrer = new Button
        {
            Text = "Enregistrer",
            Location = new Point(190, 375),
            Size = new Size(125, 38),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.None
        };

        enregistrer.FlatAppearance.BorderSize = 0;
        enregistrer.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(ReferenceSaisie) ||
                string.IsNullOrWhiteSpace(DesignationSaisie))
            {
                MessageBox.Show("Tous les champs textuels sont obligatoires.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        Controls.Add(enregistrer);

        Button annuler = new Button
        {
            Text = "Annuler",
            Location = new Point(325, 375),
            Size = new Size(100, 38),
            DialogResult = DialogResult.Cancel
        };

        Controls.Add(annuler);

        AcceptButton = enregistrer;
        CancelButton = annuler;
    }

    private void AjouterChamp(
        string texte,
        Control controle,
        int y)
    {
        Label label = new Label
        {
            Text = texte,
            Location = new Point(30, y + 5),
            Size = new Size(145, 25)
        };

        controle.Location = new Point(185, y);
        controle.Size = new Size(235, 30);

        Controls.Add(label);
        Controls.Add(controle);
    }

    private void ConfigurerNombre(
        NumericUpDown controle,
        decimal maximum,
        int decimales)
    {
        controle.Minimum = 0;
        controle.Maximum = maximum;
        controle.DecimalPlaces = decimales;
        controle.ThousandsSeparator = true;
        controle.Width = 235;
    }
}

// =========================================
// FORMULAIRE DE QUANTITE
// =========================================

internal class FormQuantite : Form
{
    private readonly NumericUpDown quantite = new();

    public int Quantite => (int)quantite.Value;

    public FormQuantite(string titre)
    {
        Text = titre;
        Size = new Size(370, 200);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;

        Label label = new Label
        {
            Text = "Quantité à traiter :",
            Location = new Point(25, 25),
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        quantite.Location = new Point(25, 65);
        quantite.Size = new Size(290, 30);
        quantite.Minimum = 1;
        quantite.Maximum = 1000000;
        quantite.Value = 1;

        Button valider = new Button
        {
            Text = "Valider",
            Location = new Point(105, 110),
            Size = new Size(105, 35),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.OK
        };

        Button annuler = new Button
        {
            Text = "Annuler",
            Location = new Point(220, 110),
            Size = new Size(95, 35),
            DialogResult = DialogResult.Cancel
        };

        Controls.Add(label);
        Controls.Add(quantite);
        Controls.Add(valider);
        Controls.Add(annuler);

        AcceptButton = valider;
        CancelButton = annuler;
    }
}