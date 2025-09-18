using System.Collections.Generic;

public static class CitasManager
{
    public static List<Cita> Citas { get; } = new List<Cita>();

    public static void AgregarCita(Cita cita)
    {
        Citas.Add(cita);
    }

    public static void EditarCita(int id, Cita nuevaCita)
    {
        var index = Citas.FindIndex(c => c.Id == id);
        if (index >= 0)
            Citas[index] = nuevaCita;
    }

    public static void EliminarCita(int id)
    {
        Citas.RemoveAll(c => c.Id == id);
    }
}