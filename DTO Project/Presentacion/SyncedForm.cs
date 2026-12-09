using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    // Formulario base que se mantiene sincronizado con los cambios de datos.
    // Se suscribe a DataSync al cargarse y se desuscribe al cerrarse/destruirse,
    // por lo que abrir y cerrar formularios repetidamente no acumula suscripciones.
    public class SyncedForm : Form
    {
        private bool subscribed;

        // Tipos de cambio que le interesan al formulario
        protected virtual DataChange WatchedChanges
        {
            get { return DataChange.None; }
        }

        // Si es true, el formulario se cierra solo cuando deja de haber un jugador activo valido
        protected virtual bool RequiresActivePlayer
        {
            get { return false; }
        }

        // Recarga los datos mostrados. Se ejecuta en el hilo de la interfaz
        protected virtual void OnDataChanged(DataChange change)
        {
        }

        // Al cargarse el formulario se suscribe a los avisos de cambios de datos (no en el modo diseno).
        // Si el formulario necesita un jugador activo y no hay uno vivo, se cierra: la restriccion no depende solo del menu ni de botones deshabilitados
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode)
            {
                return;
            }
            if (RequiresActivePlayer && ActivePlayerSession.GetActivePlayer() == null)
            {
                // Se cierra cuando termina de cargarse (cerrar dentro del propio Load es poco fiable en WinForms)
                BeginInvoke(new Action(Close));
                return;
            }
            Subscribe();
        }

        // Al cerrarse el formulario se desuscribe de los avisos de cambios de datos
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Unsubscribe();
            base.OnFormClosed(e);
        }

        // Al destruirse el formulario se asegura de desuscribirse
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Unsubscribe();
            }
            base.Dispose(disposing);
        }

        // Se suscribe a DataSync una sola vez
        private void Subscribe()
        {
            if (subscribed)
            {
                return;
            }
            DataSync.Changed += HandleChange;
            subscribed = true;
        }

        // Se desuscribe de DataSync (no hace nada si no estaba suscrito)
        private void Unsubscribe()
        {
            if (!subscribed)
            {
                return;
            }
            DataSync.Changed -= HandleChange;
            subscribed = false;
        }

        // Recibe un aviso de cambio: lo pasa al hilo de la interfaz, cierra el formulario si ya no hay jugador activo valido y llama a OnDataChanged si el cambio le interesa
        private void HandleChange(DataChange change)
        {
            if (IsDisposed || Disposing)
            {
                return;
            }
            if (InvokeRequired)
            {
                if (IsHandleCreated)
                {
                    BeginInvoke(new Action<DataChange>(HandleChange), change);
                }
                return;
            }
            if (RequiresActivePlayer
                && (change & (DataChange.Players | DataChange.ActivePlayer)) != DataChange.None
                && ActivePlayerSession.GetActivePlayer() == null)
            {
                // El aviso anterior pudo haber cerrado ya este formulario
                if (!IsDisposed && !Disposing)
                {
                    Close();
                }
                return;
            }
            if ((change & WatchedChanges) != DataChange.None)
            {
                OnDataChanged(change);
            }
        }
    }
}
