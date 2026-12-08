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
    public partial class EnemyCRUD : Form
    {
        public EnemyCRUD()
        {
            InitializeComponent();
            dgEnemyIndex.ReadOnly = true;
            dgEnemyCUD.ReadOnly = true;
            hideAll();
            showRead();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            hideAll();
            showCreate();
        }

        public void hideAll()
        {
            dgEnemyIndex.Visible = false;
            lbAtk.Visible = false;
            lbDef.Visible = false;
            lbElement.Visible = false;
            lbHp.Visible = false;
            lbName.Visible = false;
            txtName.Visible = false;
            numAtk.Visible = false;
            numDef.Visible = false;
            numHp.Visible = false;
            lbStats.Visible = false;
            cbElement.Visible = false;
            btnAddEnemy.Visible = false;
            btnClean.Visible = false;
            dgEnemyCUD.Visible = false;
            btnUpdateEnemy.Visible = false;
            lbUpdateEnemy.Visible = false;
            cbEnemy.Visible = false;
            btnDeleteEnemy.Visible = false;
            errorProvider1.Clear();
        }

        public void showRead()
        {
            dgEnemyIndex.Visible = true;
            dgEnemyIndex.DataSource = null;
            DataEnemy dataEnemy = new DataEnemy();
            dgEnemyIndex.DataSource = dataEnemy.translateEnemy();

            dgEnemyIndex.Columns["Name"].DisplayIndex = 0;
            dgEnemyIndex.Columns["Element"].DisplayIndex = 1;
        }

        public void showCreate()
        {
            lbAtk.Visible = true;
            lbDef.Visible = true;
            lbElement.Visible = true;
            lbHp.Visible = true;
            lbName.Visible = true;
            txtName.Visible = true;
            numAtk.Visible = true;
            numDef.Visible = true;
            numHp.Visible = true;
            lbStats.Visible = true;
            cbElement.Visible = true;
            btnAddEnemy.Visible = true;
            btnClean.Visible = true;

            showDg();
            loadComboBoxes();
        }

        public void showDg()
        {
            dgEnemyCUD.Visible = true;
            dgEnemyCUD.DataSource = null;
            DataEnemy dataEnemy = new DataEnemy();
            dgEnemyCUD.DataSource = dataEnemy.translateEnemy();

            dgEnemyCUD.Columns["Name"].DisplayIndex = 0;
            dgEnemyCUD.Columns["Element"].DisplayIndex = 1;
        }

        private void btnAddEnemy_Click(object sender, EventArgs e)
        {
            try
            {
                Enemy enemy = new Enemy
                {
                    Name = txtName.Text,
                    Hp = (int)numHp.Value,
                    Atk = (int)numAtk.Value,
                    Def = (int)numDef.Value,
                    ElementId = (cbElement.SelectedItem as Element)?.Id ?? 0
                };
                EnemyValidations validations = new EnemyValidations();
                if (validations.isEnemyValid(enemy, errorProvider1, txtName))
                {
                    DataEnemy dataEnemy = new DataEnemy();
                    dataEnemy.SaveEnemy(enemy);
                    MessageBox.Show("Enemy added successfully.");



                }
                cleanAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            hideAll();
            showRead();
        }

        public void showUpdate()
        {
            lbAtk.Visible = true;
            lbDef.Visible = true;
            lbElement.Visible = true;
            lbHp.Visible = true;
            lbName.Visible = true;
            txtName.Visible = true;
            numAtk.Visible = true;
            numDef.Visible = true;
            numHp.Visible = true;
            lbStats.Visible = true;
            cbElement.Visible = true;
            btnUpdateEnemy.Visible = true;
            btnClean.Visible = true;
            lbUpdateEnemy.Visible = true;
            cbEnemy.Visible = true;
            showDg();
            loadComboBoxes();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            hideAll();
            showUpdate();
        }

        public void showDelete()
        {
            btnDeleteEnemy.Visible = true;
            lbUpdateEnemy.Visible = true;
            cbEnemy.Visible = true;
            showDg();
            loadComboBoxes();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            hideAll();
            showDelete();
        }

        public void loadElements()
        {
            DataElement dataElement = new DataElement();
            List<Element> elements = dataElement.GetAllElements();
            cbElement.DataSource = elements;
            cbElement.DisplayMember = "Name";
            cbElement.ValueMember = "Id";
        }

        public void loadEnemies()
        {
            DataEnemy dataEnemy = new DataEnemy();
            List<Enemy> enemies = dataEnemy.GetAllEnemies();
            cbEnemy.DataSource = enemies;
            cbEnemy.DisplayMember = "Name";
            cbEnemy.ValueMember = "Id";
        }

        public void loadComboBoxes()
        {
            loadElements();
            loadEnemies();
        }

        private void cbEnemy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbEnemy.SelectedItem is Enemy selectedEnemy)
            {
                txtName.Text = selectedEnemy.Name;
                numHp.Value = selectedEnemy.Hp;
                numAtk.Value = selectedEnemy.Atk;
                numDef.Value = selectedEnemy.Def;
                // Set the selected element in the cbElement ComboBox
                DataElement dataElement = new DataElement();
                Element enemyElement = dataElement.GetAllElements().Find(e => e.Id == selectedEnemy.ElementId);
                if (enemyElement != null)
                {
                    cbElement.SelectedItem = enemyElement;
                }
            }
        }

        public void cleanAll()
        {
            txtName.Text = "";
            numHp.Value = 1;
            numAtk.Value = 1;
            numDef.Value = 1;
            loadComboBoxes();
            showDg();
            errorProvider1.Clear();
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            cleanAll();
        }

        private void btnUpdateEnemy_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbEnemy.SelectedItem is Enemy selectedEnemy)
                {
                    selectedEnemy.Name = txtName.Text;
                    selectedEnemy.Hp = (int)numHp.Value;
                    selectedEnemy.Atk = (int)numAtk.Value;
                    selectedEnemy.Def = (int)numDef.Value;
                    selectedEnemy.ElementId = (cbElement.SelectedItem as Element)?.Id ?? 0;
                    EnemyValidations validations = new EnemyValidations();
                    if (validations.isEnemyValid(selectedEnemy, errorProvider1, txtName))
                    {
                        DataEnemy dataEnemy = new DataEnemy();
                        dataEnemy.UpdateEnemy(selectedEnemy);
                        MessageBox.Show("Enemy updated successfully.");
                        cleanAll();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnDeleteEnemy_Click(object sender, EventArgs e)
        {
            DataEnemy dataEnemy = new DataEnemy();
            if (cbEnemy.SelectedItem is Enemy selectedEnemy)
            {
                if (MessageBox.Show($"Are you sure you want to delete {selectedEnemy.Name}?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        EnemyValidations validations = new EnemyValidations();
                        if (validations.isEnemyDeletable(errorProvider1, cbEnemy))
                        {
                            dataEnemy.DeleteEnemy(selectedEnemy.Id);
                            MessageBox.Show("Enemy deleted successfully.");
                            cleanAll();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}");
                    }
                }
            }
        }
    }
}
