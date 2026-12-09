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
    public partial class ItemCRUD : SyncedForm
    {
        // Se actualiza cuando cambian los objetos o los elementos
        protected override DataChange WatchedChanges
        {
            get { return DataChange.Items | DataChange.Elements; }
        }

        // Recarga la tabla y los ComboBox visibles cuando cambian los objetos o los elementos, conservando la seleccion actual
        protected override void OnDataChanged(DataChange change)
        {
            // Se conservan las selecciones actuales de los ComboBox
            int? selectedElementId = cbElement.SelectedValue as int?;
            int? selectedItemId = cbItem.SelectedValue as int?;
            if (dgItemRead.Visible)
            {
                showRead();
            }
            if (dgItemCRUD.Visible)
            {
                showDg();
            }
            loadElementComboBox();
            loadItemComboBox();
            if (selectedElementId.HasValue)
            {
                cbElement.SelectedValue = selectedElementId.Value;
            }
            if (selectedItemId.HasValue)
            {
                cbItem.SelectedValue = selectedItemId.Value;
            }
        }

        // Configuracion inicial del formulario: tablas de solo lectura y vista de consulta
        public ItemCRUD()
        {
            InitializeComponent();
            cbItem.SelectedIndexChanged += cbItem_SelectedIndexChanged;
            dgItemRead.ReadOnly = true;
            dgItemCRUD.ReadOnly = true;
            hideAll();
            showRead();
        }

        // Oculta todos los controles de las vistas de crear, leer, actualizar y eliminar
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
        // Muestra la tabla de solo lectura con todos los objetos
        public void showRead()
        {
            dgItemRead.Visible = true;
            dgItemRead.DataSource = null;
            dataItem dataItem = new dataItem();
            dgItemRead.DataSource = dataItem.translateItem();
        }

        // Muestra la tabla de objetos usada en las vistas de actualizar y eliminar
        public void showDg()
        {
            dgItemCRUD.Visible = true;
            dgItemCRUD.DataSource = null;
            dataItem dataItem = new dataItem();
            dgItemCRUD.DataSource = dataItem.translateItem();
        }

        // Llena el ComboBox de elementos con los elementos de la base de datos
        public void loadElementComboBox()
        {
            cbElement.DataSource = null;
            DataElement dataElement = new DataElement();
            cbElement.DataSource = dataElement.GetAllElements();
            cbElement.DisplayMember = "Name";
            cbElement.ValueMember = "Id";
        }

        // Llena el ComboBox de objetos con los objetos de la base de datos
        public void loadItemComboBox()
        {
            cbItem.DataSource = null;
            dataItem dataItem = new dataItem();
            cbItem.DataSource = dataItem.GetItems();
            cbItem.DisplayMember = "Name";
            cbItem.ValueMember = "Id";
        }

        // Recarga los dos ComboBox (elementos y objetos)
        public void loadComboBoxes()
        {
            loadElementComboBox();
            loadItemComboBox();
        }

        // Muestra los controles para crear un objeto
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

        // Cambia a la vista de crear objeto
        private void btnCreate_Click(object sender, EventArgs e)
        {
            hideAll();
            showAdd();
        }

        // Cambia a la vista de consultar objetos
        private void btnRead_Click(object sender, EventArgs e)
        {
            hideAll();
            showRead();
        }

        // Cambia a la vista de actualizar objeto
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            hideAll();
            showUpdate();
        }

        // Muestra los controles para actualizar un objeto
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

        // Muestra los controles para eliminar un objeto
        public void showDelete()
        {
            lbUpdateItem.Visible = true;
            cbItem.Visible = true;
            btnDeleteItem.Visible = true;

            showDg();
            loadComboBoxes();
        }

        // Cambia a la vista de eliminar objeto
        private void btnDelete_Click(object sender, EventArgs e)
        {

            hideAll();
            showDelete();
        }

        // Valida los datos del formulario y guarda un objeto nuevo en la base de datos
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

        // Evento del boton de guardar un objeto nuevo
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            createItem();
        }

        // Valida los datos y actualiza el objeto seleccionado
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

        // Al elegir un objeto, copia sus datos a los controles de edicion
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

        // Elimina el objeto seleccionado de la base de datos
        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            dataItem dataItem = new dataItem();
            int id = (int)cbItem.SelectedValue;
            dataItem.DeleteItem(id);
            cleanAll();
        }

        // Limpia los campos del formulario y recarga los ComboBox
        public void cleanAll()
        {
            txtName.Text = "";
            loadComboBoxes();
            numValue.Value = 1;
            errorProvider1.Clear();
            
            showDg();
        }

        // Evento del boton de limpiar el formulario
        private void btnClear_Click(object sender, EventArgs e)
        {
            cleanAll();
        }
    }
}
