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

        // Muestra los controles para crear un elemento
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
        // Muestra los controles para actualizar un elemento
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

        // Muestra los controles para eliminar un elemento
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

        // Muestra la tabla de elementos usada en las vistas de actualizar y eliminar
        public void dgCRUDShow()
        {
            dgCRUD.Visible = true;
            dgCRUD.DataSource = null;
            dgCRUD.DataSource = translateID();
        }

        // Cambia a la vista de consultar elementos
        private void btnRead_Click(object sender, EventArgs e)
        {
            hideAll();
            dgIndexShow();
        }

        // Cambia a la vista de actualizar elemento
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            showUpdate();

        }

        // Cambia a la vista de eliminar elemento
        private void btnDelete_Click(object sender, EventArgs e)
        {
            showDelete();
        }

        // Llena el ComboBox de nombres con los elementos de la base de datos
        public void cbNameFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbName.DataSource = elements;
            cbName.DisplayMember = "Name";
            cbName.ValueMember = "Id";


        }

        // Llena el ComboBox de ventaja (contra quien es fuerte) con los elementos de la base de datos
        public void cbAdvantageFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbAdvantage.DataSource = elements;
            cbAdvantage.DisplayMember = "Name";
            cbAdvantage.ValueMember = "Id";
        }

        // Llena el ComboBox de resistencia con los elementos de la base de datos
        public void cbResistanceFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbResistance.DataSource = elements;
            cbResistance.DisplayMember = "Name";
            cbResistance.ValueMember = "Id";
        }

        // Llena el ComboBox de inmunidad con los elementos de la base de datos
        public void cbNullFill()
        {
            List<Element> elements = dataElement.GetAllElements();
            cbNull.DataSource = elements;
            cbNull.DisplayMember = "Name";
            cbNull.ValueMember = "Id";
        }

        // Recarga los tres ComboBox de vinculos entre elementos
        public void cbFill()
        {
            cbAdvantageFill();
            cbResistanceFill();
            cbNullFill();
            cbNameFill();
        }

        // Limpia los campos del formulario
        public void cleanAll()
        {
            txtName.Text = "";
            txtUpdateName.Text = "";

            cbFill();
        }

        // Al elegir un elemento, muestra sus vinculos de ventaja, resistencia e inmunidad
        private void cbName_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbName.SelectedItem is Element element)
            {
                cbAdvantage.SelectedValue = element.AdvantageId;
                cbResistance.SelectedValue = element.ResistanceId;
                cbNull.SelectedValue = element.NullId;
            }
        }

        // Evento del boton de limpiar el formulario
        private void btnClean_Click(object sender, EventArgs e)
        {
            cleanAll();
        }

        // Valida los datos del formulario y guarda un elemento nuevo en la base de datos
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

        // Valida los datos y actualiza el elemento seleccionado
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

        // Elimina el elemento seleccionado si existe otro al que reasignar sus enemigos y objetos (primero se valida, despues se pide confirmacion).
        // Los enemigos y objetos no se eliminan: pasan al primer elemento disponible, todo en una sola transaccion (ver DataElement.DeleteElement)
        private void btnDeleteElement_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                if (cbName.SelectedItem is Element selectedElement)
                {
                    if (validations.isElementDeletable(selectedElement.Id, errorProvider1, cbName))
                    {
                        Element replacement = dataElement.GetFirstOtherElement(selectedElement.Id)!;
                        string question = $"Are you sure you want to delete this element?\n\nIts enemies and items will not be deleted: they will be reassigned to \"{replacement.Name}\".";
                        if (MessageBox.Show(question, "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            ElementDeleteResult result = dataElement.DeleteElement(selectedElement.Id);
                            MessageBox.Show(result.GetMessage(), "Delete element", MessageBoxButtons.OK,
                                result.Status == ElementDeleteStatus.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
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

        // Si no hay ningun elemento en la base de datos, crea los elementos iniciales (Grass, Water y Fire).
        // Antes se creaban con 3 elementos o menos, pero ahora se puede eliminar hasta dejar uno solo y esos tres se volverian a agregar al abrir el formulario
        public void failSafe()
        {
            if (dataElement.GetAllElements().Count == 0)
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
