using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO_Project.Datos;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    public partial class ItemCRUD : Form
    {
        public ItemCRUD()
        {
            InitializeComponent();
            cbItem.SelectedIndexChanged += cbItem_SelectedIndexChanged;
            dgItemRead.ReadOnly = true;
            dgItemCRUD.ReadOnly = true;
            hideAll();
            showRead();
        }

        public void hideAll()
        {
            dgItemRead.Visible = false;
            lbName.Visible = false;
            lbElement.Visible = false;
            lbValue.Visible = false;
            lbUpdateItem.Visible = false;
            txtName.Visible = false;
            cbElement.Visible = false;
            numValue.Visible = false;
            cbItem.Visible = false;
            dgItemCRUD.Visible = false;
            btnAddItem.Visible = false;
            btnUpdateItem.Visible = false;
            btnDeleteItem.Visible = false;
            btnClear.Visible = false;
            errorProvider1.Clear();

        }
        public void showRead()
        {
            dgItemRead.Visible = true;
            dgItemRead.DataSource = null;
            dataItem dataItem = new dataItem();
            dgItemRead.DataSource = dataItem.translateItem();
        }

        public void showDg()
        {
            dgItemCRUD.Visible = true;
            dgItemCRUD.DataSource = null;
            dataItem dataItem = new dataItem();
            dgItemCRUD.DataSource = dataItem.translateItem();
        }

        public void loadElementComboBox()
        {
            cbElement.DataSource = null;
            DataElement dataElement = new DataElement();
            cbElement.DataSource = dataElement.GetAllElements();
            cbElement.DisplayMember = "Name";
            cbElement.ValueMember = "Id";
        }

        public void loadItemComboBox()
        {
            cbItem.DataSource = null;
            dataItem dataItem = new dataItem();
            cbItem.DataSource = dataItem.GetItems();
            cbItem.DisplayMember = "Name";
            cbItem.ValueMember = "Id";
        }

        public void loadComboBoxes()
        {
            loadElementComboBox();
            loadItemComboBox();
        }

        public void showAdd()
        {
            lbName.Visible = true;
            lbElement.Visible = true;
            lbValue.Visible = true;
            txtName.Visible = true;
            cbElement.Visible = true;
            numValue.Visible = true;
            btnAddItem.Visible = true;
            btnClear.Visible = true;
            showDg();
            loadComboBoxes();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            hideAll();
            showAdd();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            hideAll();
            showRead();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            hideAll();
            showUpdate();
        }

        public void showUpdate()
        {
            lbName.Visible = true;
            lbElement.Visible = true;
            lbValue.Visible = true;
            lbUpdateItem.Visible = true;
            txtName.Visible = true;
            cbElement.Visible = true;
            numValue.Visible = true;
            cbItem.Visible = true;
            btnUpdateItem.Visible = true;
            btnClear.Visible = true;
            showDg();
            loadComboBoxes();
        }

        public void showDelete()
        {
            lbUpdateItem.Visible = true;
            cbItem.Visible = true;
            btnDeleteItem.Visible = true;

            showDg();
            loadComboBoxes();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            hideAll();
            showDelete();
        }

        public void createItem()
        {
            try
            {
                string name = txtName.Text;
                int type = (int)cbElement.SelectedValue;
                int value = (int)numValue.Value;
                ItemValidations itemValidations = new ItemValidations();
                if (itemValidations.ValidateItem(name, type, value, errorProvider1, txtName))
                {
                    dataItem dataItem = new dataItem();
                    dataItem.SaveItem(name, type, value);
                    MessageBox.Show("Item created successfully.");
                    showDg();
                    loadComboBoxes();
                    cleanAll();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating item: {ex.Message}");
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            createItem();
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            try
            {

                int id = (int)cbItem.SelectedValue;
                string newName = txtName.Text;
                int newType = (int)cbElement.SelectedValue;
                int newValue = (int)numValue.Value;
                ItemValidations itemValidations = new ItemValidations();
                if (itemValidations.ValidateItem(newName, newType, newValue, errorProvider1, txtName))
                {
                    dataItem dataItem = new dataItem();
                    dataItem.UpdateItem(id, newName, newType, newValue);
                    MessageBox.Show("Item updated successfully.");
                    showDg();
                    loadComboBoxes();
                    cleanAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating item: {ex.Message}");
            }
        }

        private void cbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cbItem.SelectedValue is Item selectedItem)
            {
                
                txtName.Text = selectedItem.Name;
                DataElement dataElement = new DataElement();
                Element enemyElement = dataElement.GetAllElements().Find(e => e.Id == selectedItem.Type);
                cbElement.SelectedIndex = cbElement.FindStringExact(enemyElement?.Name ?? string.Empty);
                numValue.Value = selectedItem.Value;
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            dataItem dataItem = new dataItem();
            int id = (int)cbItem.SelectedValue;
            dataItem.DeleteItem(id);
            cleanAll();
        }

        public void cleanAll()
        {
            txtName.Text = "";
            loadComboBoxes();
            numValue.Value = 1;
            errorProvider1.Clear();
            
            showDg();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cleanAll();
        }
    }
}
