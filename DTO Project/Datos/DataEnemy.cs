using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;

namespace DTO_Project.Datos
{
    internal class DataEnemy
    {
        public void SaveEnemy(Enemy enemy)
        {
            using (var context = new AppDbContext())
            {
                context.Enemies.Add(enemy);
                context.SaveChanges();
            }
        }
        
        public List<Enemy> GetAllEnemies()
        {
            using (var context = new AppDbContext())
            {
                return context.Enemies.ToList();
            }
        }

        

        public List<EnemyDTO> translateEnemy()
        {
            using (var context = new AppDbContext())
            {
                var enemies = context.Enemies.ToList();
                var enemyDTOs = new List<EnemyDTO>();
                foreach (var enemy in enemies)
                {
                    var element = context.Elements.Find(enemy.ElementId);
                    var enemyDTO = new EnemyDTO
                    {
                        Name = enemy.Name,
                        Element = element?.Name ?? "N/A",
                        Hp = enemy.Hp,
                        Attack = enemy.Atk,
                        Defense = enemy.Def
                    };
                    enemyDTOs.Add(enemyDTO);
                }
                return enemyDTOs;
            }
        }

        public void UpdateEnemy(Enemy enemy)
        {
            using (var context = new AppDbContext())
            {
                var existingEnemy = context.Enemies.Find(enemy.Id);
                if (existingEnemy != null)
                {
                    existingEnemy.Name = enemy.Name;
                    existingEnemy.ElementId = enemy.ElementId;
                    existingEnemy.Hp = enemy.Hp;
                    existingEnemy.Atk = enemy.Atk;
                    existingEnemy.Def = enemy.Def;
                    context.SaveChanges();
                }
            }
        }

        public void DeleteEnemy(int id)
        {
            using (var context = new AppDbContext())
            {
                var enemyToDelete = context.Enemies.Find(id);
                if (enemyToDelete != null)
                {
                    context.Enemies.Remove(enemyToDelete);
                    context.SaveChanges();
                }
            }
        }
    }
}
