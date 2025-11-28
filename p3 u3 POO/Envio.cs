namespace P3_U3_POO // Definición del espacio de nombres del proyecto
{
    // Clase abstracta base para tipos de envío
    public abstract class Envio
    {
        // Propiedad abstracta para el tipo de envío (implementada en clases derivadas)
        public abstract string Tipo { get; }
        // Propiedad abstracta para la tarifa del envío (implementada en clases derivadas)
        public abstract double Tarifa { get; }
        // Propiedad abstracta para tiempo estimado de envío (implementada en clases derivadas)
        public abstract string Tiempo { get; }
    }

    // Clase que hereda de Envio para envíos regulares con diferentes opciones
    public class EnvioRegular : Envio
    {
        private int opcion; // opción seleccionada para determinar detalles del envío

        // Constructor que recibe la opción seleccionada
        public EnvioRegular(int option)
        {
            this.opcion = option;
        }

        // Propiedad que devuelve el tipo basado en la opción (tiempo estimado)
        public override string Tipo => opcion == 1 ? "5-7 dias" : "6-10 dias";

        // Propiedad que devuelve la tarifa según la opción seleccionada
        public override double Tarifa => opcion == 1 ? 120.0 : 70.0;

        // Propiedad que devuelve el tiempo, que es igual al tipo de envío en este caso
        public override string Tiempo => Tipo;
    }

    // Clase que hereda de Envio para envíos express con opciones distintas
    public class EnvioExpress : Envio
    {
        private int opcion; // opción seleccionada para determinar detalles del envío express

        // Constructor que recibe la opción seleccionada
        public EnvioExpress(int option)
        {
            this.opcion = option;
        }

        // Propiedad que devuelve el tipo basado en la opción (tiempo estimado)
        public override string Tipo => opcion == 1 ? "2-3 dias" : "Overnight";

        // Propiedad que devuelve la tarifa según la opción seleccionada
        public override double Tarifa => opcion == 1 ? 250.0 : 450.0;

        // Propiedad que devuelve el tiempo, igual al tipo de envío
        public override string Tiempo => Tipo;
    }
}
