using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Datos
{
    internal class DataElement
    {
        ElementValidations elementValidations = new ElementValidations();
        // Guardamos un elemento en la base de datos
        public void SaveElement(Element element)
        {
            if (!elementValidations.ValidateElementName(element.Name))
            {
                MessageBox.Show("Invalid element data.");
                return;
            }

            using (var context = new AppDbContext())
            {
                context.Elements.Add(element);
                context.SaveChanges();
                DataSync.Notify(DataChange.Elements);
            }
            MessageBox.Show("Element saved successfully.");
        }
        // Obtenemos todos los elementos de la base de datos
        public List<Element> GetAllElements()
        {
            using (var context = new AppDbContext())
            {
                return context.Elements.ToList();
            }
        }
        // Traduce de ID al nombre del elemento
        public ElementDTO translateElement(Element element)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var advantageElement = context.Elements.Find(element.AdvantageId);
                    var resistanceElement = context.Elements.Find(element.ResistanceId);
                    var nullifiesElement = context.Elements.Find(element.NullId);
                    return new ElementDTO
                    {
                        Name = element.Name,
                        Advantage = advantageElement?.Name ?? "N/A",
                        Resistance = resistanceElement?.Name ?? "N/A",
                        Nullifies = nullifiesElement?.Name ?? "N/A"
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error translating element: {ex.Message}");
                return null;
            }
        }
        // Actualizamos un elemento en la base de datos
        public void UpdateElement(Element element)
        {
            if (!elementValidations.ValidateElementName(element.Name))
            {
                MessageBox.Show("Invalid element data.");
                return;
            }
            using (var context = new AppDbContext())
            {
                var existingElement = context.Elements.Find(element.Id);
                if (existingElement != null)
                {
                    existingElement.Name = element.Name;
                    existingElement.AdvantageId = element.AdvantageId;
                    existingElement.ResistanceId = element.ResistanceId;
                    existingElement.NullId = element.NullId;
                    context.SaveChanges();
                    DataSync.Notify(DataChange.Elements);
                    MessageBox.Show("Element updated successfully.");
                }
                else
                {
                    MessageBox.Show("Element not found.");
                }
            }
        }
        // Primer elemento disponible (el de menor Id) sin contar el indicado; null si no hay otro.
        // Es el elemento al que se reasignan los enemigos y objetos cuando se elimina el indicado
        public Element? GetFirstOtherElement(int elementId)
        {
            using (var context = new AppDbContext())
            {
                return context.Elements.AsNoTracking().Where(e => e.Id != elementId).OrderBy(e => e.Id).FirstOrDefault();
            }
        }

        // Elimina un elemento sin dejar referencias invalidas, todo en una sola transaccion:
        //   1) busca el primer elemento disponible que no sea el que se elimina (si no hay otro, no se elimina nada);
        //   2) reasigna a ese elemento los enemigos, objetos y movimientos que usaban el elemento eliminado (nunca se borran);
        //   3) los vinculos de otros elementos (ventaja, resistencia, inmunidad) que apuntaban a el pasan a apuntar a si mismos, que significa "sin vinculo";
        //   4) elimina el elemento.
        // Si algo falla se deshace todo (rollback) y no cambia nada. Avisa a los formularios solo si se elimino
        public ElementDeleteResult DeleteElement(int elementId)
        {
            ElementDeleteResult result = new ElementDeleteResult();
            try
            {
                using (var context = new AppDbContext())
                using (var transaction = context.Database.BeginTransaction())
                {
                    Element? elementToDelete = context.Elements.Find(elementId);
                    if (elementToDelete == null)
                    {
                        result.Status = ElementDeleteStatus.NotFound;
                        return result;
                    }
                    Element? replacement = context.Elements.Where(e => e.Id != elementId).OrderBy(e => e.Id).FirstOrDefault();
                    if (replacement == null)
                    {
                        result.Status = ElementDeleteStatus.NoReplacement;
                        return result;
                    }

                    List<Enemy> enemies = context.Enemies.Where(e => e.ElementId == elementId).ToList();
                    foreach (Enemy enemy in enemies)
                    {
                        enemy.ElementId = replacement.Id;
                    }
                    List<Item> items = context.Items.Where(i => i.Type == elementId).ToList();
                    foreach (Item item in items)
                    {
                        item.Type = replacement.Id;
                    }
                    List<Moves> moves = context.Moves.Where(m => m.ElementId == elementId).ToList();
                    foreach (Moves move in moves)
                    {
                        move.ElementId = replacement.Id;
                    }
                    List<Element> linked = context.Elements
                        .Where(e => e.Id != elementId && (e.AdvantageId == elementId || e.ResistanceId == elementId || e.NullId == elementId))
                        .ToList();
                    foreach (Element other in linked)
                    {
                        // Solo se desvincula el campo que apuntaba al elemento eliminado; los demas vinculos se conservan
                        other.AdvantageId = other.AdvantageId == elementId ? other.Id : other.AdvantageId;
                        other.ResistanceId = other.ResistanceId == elementId ? other.Id : other.ResistanceId;
                        other.NullId = other.NullId == elementId ? other.Id : other.NullId;
                    }

                    context.Elements.Remove(elementToDelete);
                    context.SaveChanges();
                    transaction.Commit();

                    result.Status = ElementDeleteStatus.Success;
                    result.ReplacementName = replacement.Name;
                    result.EnemiesReassigned = enemies.Count;
                    result.ItemsReassigned = items.Count;
                    result.MovesReassigned = moves.Count;
                    result.LinksCleared = linked.Count;
                }
            }
            catch (Exception ex)
            {
                // Al salir del using sin Commit la transaccion se deshace sola: no queda nada a medias
                System.Diagnostics.Debug.WriteLine($"DeleteElement failed: {ex}");
                return new ElementDeleteResult { Status = ElementDeleteStatus.Error };
            }
            // El elemento ya esta eliminado: se avisa a los formularios (los enemigos y objetos cambiaron de elemento)
            DataSync.Notify(DataChange.Elements | DataChange.Enemies | DataChange.Items);
            return result;
        }
    }
}
