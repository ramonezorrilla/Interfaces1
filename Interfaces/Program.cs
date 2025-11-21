public interface Imensajero
{
    void EnviarMensaje(string mensaje);
}

public class EmailSender : Imensajero {

    public void EnviarMensaje(string mensaje)
    {
        Console.WriteLine($"Enviando Email: {mensaje}");
    
    }

}

//Clase para enviar mensaje

public class SmsSender : Imensajero {
    public void EnviarMensaje(string mensaje)
    {
        Console.WriteLine($"Enviando SMS : {mensaje}");
    
    }
}

class Program {

    public static void Main(string[] args) { 
        Imensajero emailServicio = new EmailSender();
        Imensajero smsServicio = new SmsSender();

        Console.WriteLine("Pruebas de Servicios de Mensajeria");

        emailServicio.EnviarMensaje("Hola, este es un mensaje por correo");
        smsServicio.EnviarMensaje("Recordatorio: La reunión es mañana");

        Console.WriteLine("\nMensajeros en Lista-----");

        List<Imensajero> listaMensajeros = new List<Imensajero>

        { new EmailSender(),
          new SmsSender(),
        };
        foreach (var mensajero in listaMensajeros)
        {
            mensajero.EnviarMensaje("Este es un mensaje genérico para todos");
        }
    
    }

}