using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO_Project.Datos;

namespace DTO_Project.Presentacion
{
    public partial class ItemCRUD : Form
    {
        public ItemCRUD()
        {
            InitializeComponent();
            dgItemRead.ReadOnly = true;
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
    }
}
