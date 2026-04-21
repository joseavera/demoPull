using System;

// 1. EL MOLDE (La Clase): Aquí decimos cómo es un "Mensaje"
class MensajeSolidario {
    public string Texto; // Lo que queremos decir

    // La acción de mostrar el mensaje
    public void Mostrar() {
        Console.WriteLine("Mensaje para la comunidad: " + Texto);
    }
}

// 2. LA ACCIÓN: Donde usamos el molde
class Program {
    static void Main() {
        // Creamos la "galleta" (el objeto) a partir del molde
        MensajeSolidario nota = new MensajeSolidario();
        
        // Le damos un valor real
        nota.Texto = "¡Gracias por cuidar el parque de la escuela! ";

        // Usamos el objeto
        nota.Mostrar();
    }
}
