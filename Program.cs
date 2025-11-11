Gerente gerente = new Gerente("Oscar vallejo", 1, 6000, 11000);
Desarrollador desarrollador = new Desarrollador("Juan Avila", 2, 3000, "C#");
Contador contador = new Contador("ignacio colindres", 3, 4600, 40, 80);


gerente.MostrarInformacion();
desarrollador.MostrarInformacion();
contador.MostrarInformacion();

Console.WriteLine("Presione cualquier tecla para salir...");
Console.ReadKey();