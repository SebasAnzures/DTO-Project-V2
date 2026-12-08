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
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
            dgInventory.ReadOnly = true;
            dgInventory.DataSource = null;
            DataInventory dataInventory = new DataInventory();
            dgInventory.DataSource = dataInventory.GetInventories();
        }
    }
}
