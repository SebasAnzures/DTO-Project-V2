using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Negocio
{
    // Tipos de datos que pueden cambiar. Se combinan con | para avisar de varios a la vez
    [Flags]
    public enum DataChange
    {
        None = 0,
        Players = 1,
        Enemies = 2,
        Elements = 4,
        Items = 8,
        Inventory = 16,
        ActivePlayer = 32,
        All = Players | Enemies | Elements | Items | Inventory | ActivePlayer
    }

    // Punto unico de aviso de cambios. La capa de datos llama a Notify despues de guardar
    // y los formularios (SyncedForm) se suscriben solo mientras estan abiertos
    internal static class DataSync
    {
        public static event Action<DataChange>? Changed;

        // Cantidad de formularios suscritos (se usa para detectar fugas al abrir/cerrar formularios)
        public static int SubscriberCount => Changed?.GetInvocationList().Length ?? 0;

        // Avisa a todos los formularios suscritos de que cambio un tipo de datos
        public static void Notify(DataChange change)
        {
            Action<DataChange>? handlers = Changed;
            if (handlers == null)
            {
                return;
            }
            // Se recorre una copia de la lista: un formulario puede cerrarse (y desuscribirse) durante el aviso
            foreach (Action<DataChange> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(change);
                }
                catch (Exception ex)
                {
                    // Un formulario que falla al refrescarse no debe impedir que los demas se actualicen
                    System.Diagnostics.Debug.WriteLine($"DataSync handler failed: {ex}");
                }
            }
        }
    }
}
