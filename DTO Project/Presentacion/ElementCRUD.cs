using DTO_Project.Modelo;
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
    public partial class ElementCRUD : Form
    {
        // Crea una instancia de DataElement para acceder a los métodos de la clase
        DataElement dataElement = new DataElement();
        // Configuracion inicial del formulario
        public ElementCRUD()
        {
            InitializeComponent();
            dgElementIndex.ReadOnly = true;
            dgIndexShow();
        }
        // Evento del botón "Create" para crear un nuevo elemento
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Create button clicked. Implement create functionality here.");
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
    }
}
