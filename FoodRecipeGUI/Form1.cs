using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using FoodRecipeGUI;

namespace FoodRecipeGUI
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            SqliteDataAccess.InitializeDatabase();

            LoadRegions();

            if (cmbRegion.Items.Count > 0)
            {
                cmbRegion.SelectedIndex = 0;
            }
            RefreshViandsList(cmbRegion.SelectedItem?.ToString() ?? "All Regions");
        }

        private void RefreshViandsList(string selectedRegion)
        {
            if (string.IsNullOrEmpty(selectedRegion))
            {
                selectedRegion = "All Regions";
            }
                List<Viand> viandsList = SqliteDataAccess.GetViandsByRegion(selectedRegion);
                
                lbxViands.DataSource = viandsList;
                lbxViands.DisplayMember = "Name"; 

                
                if (viandsList.Count > 0)
                {
                   
                    lbxViands.SelectedIndex = 0;
                    lbxVIands_SelectedIndexChanged(null, null);
                }
                else
                {
                    
                    txbxRecipe.Text = $"No viands found for {selectedRegion}.";
                    lblLink.Text = "";
                }
        }

        private void LoadRegions()
        {
            List<string> regions = SqliteDataAccess.GetRegions();

           
            cmbRegion.DataSource = regions;
            
        }
     

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cmbRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegion.SelectedItem == null)
                return;

            string selectedRegion = cmbRegion.SelectedItem.ToString();

            RefreshViandsList(selectedRegion);

            List<Viand> viandsList = SqliteDataAccess.GetViandsByRegion(selectedRegion);

            lbxViands.DataSource = viandsList;
            lbxViands.DisplayMember = "Name";

            if (viandsList.Count > 0)
            {
                lbxVIands_SelectedIndexChanged(null, null);
            }
            else
            {
                txtRecipe.Text = "No viands found for this region.";
                lblLink.Text = "";
            }
        }
        private void lbxVIands_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbxViands.SelectedItem is Viand selectedViand)
            {
                txbxRecipe.Text = $"---{selectedViand.Name.ToUpper()} ({selectedViand.Region}) ---\n\n";
                txbxRecipe.Text += selectedViand.RecipeInstructions;
                lblLink.Text = $"Click for Video Tutorial: {selectedViand.VideoLink}";
                lblLink.Tag = selectedViand.VideoLink;
                lblLink.LinkVisited = false;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lblLink.Tag is string url && !string.IsNullOrEmpty(url))
            {
                try
                {
                    System.Diagnostics.Process.Start(url);
                    lblLink.LinkVisited = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not open link: {ex.Message}", "Error");
                }
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
