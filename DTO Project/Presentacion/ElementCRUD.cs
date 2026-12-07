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
        DataElement dataElement = new DataElement();
        public ElementCRUD()
        {
            InitializeComponent();
            dgElementIndex.ReadOnly = true;
            dgIndexShow();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        public void dgIndexShow()
        {
            dgElementIndex.Visible = true;
            dgElementIndex.DataSource = null;
            dgElementIndex.DataSource = dataElement.GetAllElements();
        }

        public void translateID()
        {
            List<Element> elements = dataElement.GetAllElements();
            foreach (Element element in elements)
            {
                // Perform translation logic here
            }
        }
    }
}
