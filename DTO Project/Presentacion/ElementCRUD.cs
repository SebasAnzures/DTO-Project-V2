using DTO_Project.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO_Project.Datos;
using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    public partial class ElementCRUD : Form
    {
        // Crea una instancia de DataElement para acceder a los métodos de la clase
        DataElement dataElement = new DataElement();
        ElementValidations validations = new ElementValidations();
        // Configuracion inicial del formulario
        public ElementCRUD()
        {
            InitializeComponent();
            failSafe();
            dgElementIndex.ReadOnly = true;
            dgCRUD.ReadOnly = true;
            hideAll();
            dgIndexShow();
            cbFill();
        }
        // Evento del botón "Create" para crear un nuevo elemento
        private void button1_Click(object sender, EventArgs e)
        {
            showCreate();
        }
        // Muestra el DataGridView del indice
        public void dgIndexShow()
        {

            dgElementIndex.Visible = true;
            dgElementIndex.DataSource = null;
            dgElementIndex.DataSource = translateID();
        }
        // Traduce los IDs de los elementos a sus nombres correspondientes y devuelve una lista de ElementDTO
        public List<ElementDTO> translateID()
        {
            List<Element> elements = dataElement.GetAllElements();
            List<ElementDTO> elementDTOs = new List<ElementDTO>();
            foreach (Element element in elements)
            {
                // Perform translation logic here
                ElementDTO elementDTO = dataElement.translateElement(element);
                elementDTOs.Add(elementDTO);
            }
            return elementDTOs;
        }
        // Oculta todos los controles del formulario
        public void hideAll()
        {
            errorProvider1.Clear();
            // Read
            dgElementIndex.Visible = false;
            // Create
            lbAdvantage.Visible = false;
            cbAdvantage.Visible = false;
            lbResistance.Visible = false;
            cbResistance.Visible = false;
            lbNull.Visible = false;
            cbNull.Visible = false;
            lbName.Visible = false;
            txtName.Visible = false;
            dgCRUD.Visible = false;
            btnAddElement.Visible = false;
            btnClean.Visible = false;
            lbAffinities.Visible = false;
            // Update
            lbUpdateName.Visible = false;
            txtUpdateName.Visible = false;
            btnUpdateElement.Visible = false;
            cbName.Visible = false;
            // Delete
            btnDeleteElement.Visible = false;
        }

        public void showCreate()
        {
            hideAll();
            lbAdvantage.Visible = true;
            cbAdvantage.Visible = true;
            lbResistance.Visible = true;
            cbResistance.Visible = true;
            lbNull.Visible = true;
            cbNull.Visible = true;
            lbName.Visible = true;
            txtName.Visible = true;
            dgCRUD.Visible = true;
            btnAddElement.Visible = true;
            btnClean.Visible = true;
            lbAffinities.Visible = true;
            dgCRUDShow();
            cbFill();
        }
        public void showUpdate()
        {
            hideAll();
            lbUpdateName.Visible = true;
            txtUpdateName.Visible = true;
            btnUpdateElement.Visible = true;
            lbAdvantage.Visible = true;
            cbAdvantage.Visible = true;
            lbResistance.Visible = true;
            cbResistance.Visible = true;
            lbNull.Visible = true;
            cbNull.Visible = true;
            lbName.Visible = true;
            dgCRUD.Visible = true;
            btnClean.Visible = true;
            lbAffinities.Visible = true;
            cbName.Visible = true;
            dgCRUDShow();
            cbFill();
        }

        public void showDelete()


        {
            hideAll();
            btnDeleteElement.Visible = true;
            cbName.Visible = true;
            lbName.Visible = true;
            dgCRUD.Visible = true;
            dgCRUDShow();
            cbNameFill();
        }

        public void dgCRUDShow()
        {
            dgCRUD.Visible = true;
            dgCRUD.DataSource = null;
            dgCRUD.DataSource = translateID();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            hideAll();
            dgIndexShow();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            showUpdate();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            showDelete();
        }

        public void cbNameFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbName.DataSource = elements;
            cbName.DisplayMember = "Name";
            cbName.ValueMember = "Id";


        }

        public void cbAdvantageFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbAdvantage.DataSource = elements;
            cbAdvantage.DisplayMember = "Name";
            cbAdvantage.ValueMember = "Id";
        }

        public void cbResistanceFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbResistance.DataSource = elements;
            cbResistance.DisplayMember = "Name";
            cbResistance.ValueMember = "Id";
        }

        public void cbNullFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbNull.DataSource = elements;
            cbNull.DisplayMember = "Name";
            cbNull.ValueMember = "Id";
        }

        public void cbFill()
        {
            cbAdvantageFill();
            cbResistanceFill();
            cbNullFill();
            cbNameFill();
        }

        public void cleanAll()
        {
            txtName.Text = "";
            txtUpdateName.Text = "";

            cbFill();
        }

        private void cbName_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbName.SelectedItem is Element element)
            {
                cbAdvantage.SelectedValue = element.AdvantageId;
                cbResistance.SelectedValue = element.ResistanceId;
                cbNull.SelectedValue = element.NullId;
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            cleanAll();
        }

        private void btnAddElement_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                Element newElement = new Element
                {
                    Name = txtName.Text,
                    AdvantageId = (int)cbAdvantage.SelectedValue,
                    ResistanceId = (int)cbResistance.SelectedValue,
                    NullId = (int)cbNull.SelectedValue
                };
                if (validations.isElementValid(newElement, errorProvider1, txtName))
                {
                    dataElement.SaveElement(newElement);
                    dgCRUDShow();
                    cbFill();
                    cleanAll();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnUpdateElement_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                if (cbName.SelectedItem is Element selectedElement)
                {

                    selectedElement.Name = txtUpdateName.Text;
                    selectedElement.AdvantageId = (int)cbAdvantage.SelectedValue;
                    selectedElement.ResistanceId = (int)cbResistance.SelectedValue;
                    selectedElement.NullId = (int)cbNull.SelectedValue;
                    if (validations.isElementValid(selectedElement, errorProvider1, txtUpdateName))
                    {
                        dataElement.UpdateElement(selectedElement);
                    }
                    dgCRUDShow();
                    cbFill();
                    cleanAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnDeleteElement_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                if (MessageBox.Show("Are you sure you want to delete this element?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (cbName.SelectedItem is Element selectedElement)
                    {
                        if (validations.isElementDeletable(selectedElement.Id, errorProvider1, cbName))
                        {
                            dataElement.DeleteElement(selectedElement.Id);
                            dgCRUDShow();
                            cbFill();
                            cleanAll();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void failSafe()
        {
            if (!validations.ValidateMinimumElements())
            {
                Element Grass = new Element { Name = "Grass", AdvantageId = 2, ResistanceId = 2, NullId = 1 };
                Element Water = new Element { Name = "Water", AdvantageId = 3, ResistanceId = 3, NullId = 2 };
                Element Fire = new Element { Name = "Fire", AdvantageId = 1, ResistanceId = 1, NullId = 3 };

                dataElement.SaveElement(Grass);
                dataElement.SaveElement(Water);
                dataElement.SaveElement(Fire);
            }
        }
    }
}
