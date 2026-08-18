// CHRISTIAN DAVID CERVANTES ESPINOZA

using System;

class Program
{
    // Listas de carreras por facultad
    static string[] listaCarrerasCE = new string[] { // Ciencias Empresariales
        "Licenciatura en Administración de Empresas",
        "Licenciatura en Contaduría Pública",
        "Licenciatura en Mercadeo y Negocios Internacionales",
        "Licenciatura en Gestión y Desarrollo Turístico",
        "Licenciatura en Gestión de Negocios Digitales",
        "Licenciatura en Relaciones Internacionales y Comercio Exterior",
        "Licenciatura en Gastronomía y Hostelería",
        "Licenciatura en Logística y Operaciones",
        "Técnico en Gestión de Ventas"
    };

    static string[] listaCarrerasIA = new string[] { // Ingeniería y Arquitectura
        "Ingeniería Química",
        "Ingeniería Mecánica",
        "Ingeniería en Desarrollo de Software", // La mejor de todas :p
        "Ingeniería en Telecomunicaciones y Redes",
        "Arquitectura",
        "Ingeniería Civil",
        "Ingeniería en Sistemas Informáticos",
        "Ingeniería Agronómica",
        "Ingeniería Industrial",
        "Ingeniería Eléctrica",
        "Ingeniería en Tecnología y Procesamiento de Alimentos",
        "Técnico en Textiles"
    };

    static string[] listaCarrerasCH = new string[] { // Ciencias y Humanidades
        "Licenciatura en Diseño Gráfico Publicitario",
        "Licenciatura en Ciencias Jurídicas",
        "Licenciatura en Periodismo y Comunicación Audiovisual",
        "Licenciatura en Idioma Inglés",
        "Licenciatura en Ciencias de la Educación con Especialidad en Idioma Inglés",
        "Licenciatura en Ciencias Religiosas"
    };

    static string[] listaCarrerasCS = new string[] { // Ciencias de la Salud
        "Doctorado en Medicina",
        "Licenciatura en Enfermería",
        "Técnico en Enfermería",
        "Licenciatura en Nutrición y Dietética",
        "Licenciatura en Química y Farmacia"
    };

    static void Main(string[] args)
    {
        // Capacidad máxima de estudiantes
        int maxEstudiantes = 50;

        // Arreglos para almacenar los datos de los estudiantes
        string[] Nombre = new string[maxEstudiantes];
        string[] Carnet = new string[maxEstudiantes];
        string[] FacultadesEstudiantes = new string[maxEstudiantes];
        string[] CarrerasEstudiantes = new string[maxEstudiantes];
        double[] Asistencia = new double[maxEstudiantes];
        double[] Nota1 = new double[maxEstudiantes];
        double[] Nota2 = new double[maxEstudiantes];
        double[] Nota3 = new double[maxEstudiantes];

        // Extras
        int contadorEstudiantes = 0;
        int opcionMenu = 0;

        // Menú principal
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine(" SISTEMA DE GESTIÓN DE CALIFICACIONES ESTUDIANTILES");
            Console.WriteLine("=========================================================");
            Console.WriteLine($"Estudiantes registrados: {contadorEstudiantes} / {maxEstudiantes}");
            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine("1. Registrar estudiante");
            Console.WriteLine("2. Mostrar estudiantes registrados");
            Console.WriteLine("3. Buscar estudiante (por Carnet o Nombre)");
            Console.WriteLine("4. Modificar estudiante");
            Console.WriteLine("5. Eliminar estudiante");
            Console.WriteLine("6. Salir");
            Console.WriteLine("---------------------------------------------------------");
            Console.Write("Seleccione una opción (1-6): ");

            if (!int.TryParse(Console.ReadLine(), out opcionMenu))
            {
                opcionMenu = 0;
            }

            switch (opcionMenu)
            {
                case 1:
                    RegistrarEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, ref contadorEstudiantes, maxEstudiantes);
                    break;

                case 2:
                    MostrarEstudiantesRegistrados(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, contadorEstudiantes);
                    break;

                case 3:
                    BuscarEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, contadorEstudiantes);
                    break;

                case 4:
                    ModificarEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, contadorEstudiantes);
                    break;

                case 5:
                    EliminarEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, ref contadorEstudiantes);
                    break;

                case 6:
                    Console.Clear();
                    Console.WriteLine("¡Gracias por utilizar el sistema!");
                    return;

                default:
                    Console.WriteLine("\nOpción no válida. Intente nuevamente.");
                    Pausar();
                    break;
            }
        }
    }

    // 1. Registrar estudiante
    static void RegistrarEstudiante(string[] Nombre, string[] Carnet, string[] FacultadesEstudiantes, string[] CarrerasEstudiantes,
                                   double[] Asistencia, double[] Nota1, double[] Nota2, double[] Nota3,
                                   ref int contadorEstudiantes, int maxEstudiantes)
    {
        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("                REGISTRO DE NUEVO ESTUDIANTE             ");
        Console.WriteLine("=========================================================");

        if (contadorEstudiantes >= maxEstudiantes)
        {
            Console.WriteLine("Se ha alcanzado el límite máximo de estudiantes registrados (50).");
            Pausar();
            return;
        }

        int pos = contadorEstudiantes;

        // 1. Nombre
        Nombre[pos] = SolicitarNombre();

        // 2. Carnet
        Carnet[pos] = SolicitarCarnetUnico(Carnet, contadorEstudiantes);

        // 3. Facultad y Carrera
        string facultadSeleccionada;
        string carreraSeleccionada;
        SolicitarFacultadYCarrera(out facultadSeleccionada, out carreraSeleccionada);
        FacultadesEstudiantes[pos] = facultadSeleccionada;
        CarrerasEstudiantes[pos] = carreraSeleccionada;

        // 4. Asistencia (%)
        Asistencia[pos] = SolicitarAsistencia();

        // 5. Registro de Notas (25%, 25%, 50%)
        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("                REGISTRO DE CALIFICACIONES               ");
        Console.WriteLine("=========================================================");
        Console.WriteLine($"Estudiante: {Nombre[pos]} | Carnet: {Carnet[pos]}");
        Console.WriteLine("---------------------------------------------------------");

        Nota1[pos] = SolicitarNota("Ingrese la Nota 1 (Ponderación 25% | 0.0 - 10.0): ");
        Nota2[pos] = SolicitarNota("Ingrese la Nota 2 (Ponderación 25% | 0.0 - 10.0): ");
        Nota3[pos] = SolicitarNota("Ingrese la Nota 3 (Ponderación 50% | 0.0 - 10.0): ");

        contadorEstudiantes++;

        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("         ESTUDIANTE REGISTRADO EXITOSAMENTE              ");
        Console.WriteLine("=========================================================");
        MostrarFichaEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, pos);
        Pausar();
    }

    // =========================================================================================================
    // 2. MOSTRAR ESTUDIANTES REGISTRADOS
    // =========================================================================================================
    static void MostrarEstudiantesRegistrados(string[] Nombre, string[] Carnet, string[] FacultadesEstudiantes, string[] CarrerasEstudiantes,
                                            double[] Asistencia, double[] Nota1, double[] Nota2, double[] Nota3,
                                            int contadorEstudiantes)
    {
        Console.Clear();
        Console.WriteLine("====================================================================================================================");
        Console.WriteLine("                                LISTA GENERAL DE ESTUDIANTES REGISTRADOS                                            ");
        Console.WriteLine("====================================================================================================================");

        if (contadorEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados en el sistema actualmente.");
            Pausar();
            return;
        }

        Console.WriteLine($"Total de alumnos inscritos: {contadorEstudiantes}");
        Console.WriteLine("{0,-4} | {1,-10} | {2,-25} | {3,-10} | {4,-5} | {5,-5} | {6,-5} | {7,-10} | {8,-10}",
            "N°", "Carnet", "Nombre", "Asistencia", "N1", "N2", "N3", "Nota Final", "Estado");
        Console.WriteLine(new string('-', 100));

        for (int i = 0; i < contadorEstudiantes; i++)
        {
            double notaFinal = CalcularNotaFinal(Nota1[i], Nota2[i], Nota3[i]);
            string estado = ObtenerEstado(notaFinal, Asistencia[i]);

            Console.WriteLine("{0,-4} | {1,-10} | {2,-25} | {3,8:F1}% | {4,5:F1} | {5,5:F1} | {6,5:F1} | {7,10:F2} | {8,-10}",
                (i + 1),
                Carnet[i],
                TruncarTexto(Nombre[i], 25),
                Asistencia[i],
                Nota1[i],
                Nota2[i],
                Nota3[i],
                notaFinal,
                estado
            );
        }

        Console.WriteLine("--------------------------------------------------------------------------------------------------------------------");
        Console.WriteLine("Requisitos para Aprobar: Nota Final >= 6.0 y Asistencia >= 75.0%");
        Pausar();
    }

    // =========================================================================================================
    // 3. BUSCAR ESTUDIANTE (POR CARNET O POR NOMBRE)
    // =========================================================================================================
    static void BuscarEstudiante(string[] Nombre, string[] Carnet, string[] FacultadesEstudiantes, string[] CarrerasEstudiantes,
                                 double[] Asistencia, double[] Nota1, double[] Nota2, double[] Nota3,
                                 int contadorEstudiantes)
    {
        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("                   BÚSQUEDA DE ESTUDIANTE                ");
        Console.WriteLine("=========================================================");

        if (contadorEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados en el sistema.");
            Pausar();
            return;
        }

        Console.WriteLine("Seleccione el método de búsqueda:");
        Console.WriteLine("1. Buscar por carnet");
        Console.WriteLine("2. Buscar por nombre");
        Console.WriteLine("3. Regresar al menú principal");
        Console.Write("Seleccione una opción (1-3): ");

        int opcionBusqueda;
        if (!int.TryParse(Console.ReadLine(), out opcionBusqueda))
        {
            opcionBusqueda = 0;
        }

        if (opcionBusqueda == 3)
        {
            return;
        }

        if (opcionBusqueda == 1)
        {
            Console.Write("Ingrese el carnet del estudiante a buscar: ");
            string carnetBuscado = Console.ReadLine()?.Trim() ?? "";

            int indiceEncontrado = -1;
            for (int i = 0; i < contadorEstudiantes; i++)
            {
                if (string.Equals(Carnet[i], carnetBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    indiceEncontrado = i;
                    break;
                }
            }

            Console.Clear();
            if (indiceEncontrado != -1)
            {
                Console.WriteLine("=========================================================");
                Console.WriteLine("               ESTUDIANTE ENCONTRADO                     ");
                Console.WriteLine("=========================================================");
                MostrarFichaEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, indiceEncontrado);
            }
            else
            {
                Console.WriteLine($"No se encontró ningún estudiante con el carnet \"{carnetBuscado}\".");
            }
        }
        else if (opcionBusqueda == 2)
        {
            Console.Write("Ingrese el nombre del estudiante a buscar: ");
            string nombreBuscado = Console.ReadLine()?.Trim() ?? "";

            int coincidencias = 0;
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine($"        RESULTADOS DE BÚSQUEDA PARA: \"{nombreBuscado}\"");
            Console.WriteLine("=========================================================");

            for (int i = 0; i < contadorEstudiantes; i++)
            {
                if (Nombre[i].IndexOf(nombreBuscado, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MostrarFichaEstudiante(Nombre, Carnet, FacultadesEstudiantes, CarrerasEstudiantes, Asistencia, Nota1, Nota2, Nota3, i);
                    Console.WriteLine();
                    coincidencias++;
                }
            }

            if (coincidencias == 0)
            {
                Console.WriteLine($"No se encontró ningún estudiante con el nombre \"{nombreBuscado}\".");
            }
            else
            {
                Console.WriteLine($"Total de coincidencias encontradas: {coincidencias}");
            }
        }
        else
        {
            Console.WriteLine("Opción no válida.");
        }

        Pausar();
    }

    // =========================================================================================================
    // 4. MODIFICAR ESTUDIANTE
    // =========================================================================================================
    static void ModificarEstudiante(string[] Nombre, string[] Carnet, string[] FacultadesEstudiantes, string[] CarrerasEstudiantes,
                                    double[] Asistencia, double[] Nota1, double[] Nota2, double[] Nota3,
                                    int contadorEstudiantes)
    {
        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("               MODIFICAR DATOS DE ESTUDIANTE             ");
        Console.WriteLine("=========================================================");

        if (contadorEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados para modificar.");
            Pausar();
            return;
        }

        Console.Write("Ingrese el carnet del estudiante que desea modificar: ");
        string carnetBuscado = Console.ReadLine()?.Trim() ?? "";

        int pos = -1;
        for (int i = 0; i < contadorEstudiantes; i++)
        {
            if (string.Equals(Carnet[i], carnetBuscado, StringComparison.OrdinalIgnoreCase))
            {
                pos = i;
                break;
            }
        }

        if (pos == -1)
        {
            Console.WriteLine("No se encontró ningún estudiante con el carnet ingresado.");
            Pausar();
            return;
        }

        bool salirModificacion = false;
        while (!salirModificacion)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine($" MODIFICANDO A: {Nombre[pos]} ({Carnet[pos]})");
            Console.WriteLine("=========================================================");
            Console.WriteLine("1. Modificar Nombre");
            Console.WriteLine("2. Modificar Carnet");
            Console.WriteLine("3. Modificar Facultad y Carrera");
            Console.WriteLine("4. Modificar Porcentaje de Asistencia");
            Console.WriteLine("5. Modificar Notas (Nota 1, Nota 2, Nota 3)");
            Console.WriteLine("6. Modificar Todos los Datos");
            Console.WriteLine("7. Volver al menú principal");
            Console.WriteLine("---------------------------------------------------------");
            Console.Write("Seleccione qué desea modificar (1-7): ");

            int opcionModificar;
            if (!int.TryParse(Console.ReadLine(), out opcionModificar))
            {
                opcionModificar = 0;
            }

            switch (opcionModificar)
            {
                case 1:
                    Nombre[pos] = SolicitarNombre();
                    Console.WriteLine("Nombre modificado exitosamente");
                    Pausar();
                    break;

                case 2:
                    Carnet[pos] = SolicitarCarnetParaModificar(Carnet, contadorEstudiantes, pos);
                    Console.WriteLine("Carnet modificado exitosamente");
                    Pausar();
                    break;

                case 3:
                    string nuevaFacultad;
                    string nuevaCarrera;
                    SolicitarFacultadYCarrera(out nuevaFacultad, out nuevaCarrera);
                    FacultadesEstudiantes[pos] = nuevaFacultad;
                    CarrerasEstudiantes[pos] = nuevaCarrera;
                    Console.WriteLine("Facultad y Carrera modificadas exitosamente");
                    Pausar();
                    break;

                case 4:
                    Asistencia[pos] = SolicitarAsistencia();
                    Console.WriteLine("Porcentaje de asistencia modificado exitosamente");
                    Pausar();
                    break;

                case 5:
                    Console.Clear();
                    Console.WriteLine("=========================================================");
                    Console.WriteLine("               MODIFICACIÓN DE NOTAS                     ");
                    Console.WriteLine("=========================================================");
                    Nota1[pos] = SolicitarNota("Ingrese la nueva Nota 1 (25%): ");
                    Nota2[pos] = SolicitarNota("Ingrese la nueva Nota 2 (25%): ");
                    Nota3[pos] = SolicitarNota("Ingrese la nueva Nota 3 (50%): ");
                    Console.WriteLine("Notas modificadas exitosamente");
                    Pausar();
                    break;

                case 6:
                    Nombre[pos] = SolicitarNombre();
                    Carnet[pos] = SolicitarCarnetParaModificar(Carnet, contadorEstudiantes, pos);
                    SolicitarFacultadYCarrera(out nuevaFacultad, out nuevaCarrera);
                    FacultadesEstudiantes[pos] = nuevaFacultad;
                    CarrerasEstudiantes[pos] = nuevaCarrera;
                    Asistencia[pos] = SolicitarAsistencia();
                    Nota1[pos] = SolicitarNota("Ingrese la nueva Nota 1 (25%): ");
                    Nota2[pos] = SolicitarNota("Ingrese la nueva Nota 2 (25%): ");
                    Nota3[pos] = SolicitarNota("Ingrese la nueva Nota 3 (50%): ");
                    Console.WriteLine("Todos los datos han sido modificados exitosamente");
                    Pausar();
                    break;

                case 7:
                    salirModificacion = true;
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    Pausar();
                    break;
            }
        }
    }

    // =========================================================================================================
    // 5. ELIMINAR ESTUDIANTE (Con Confirmación)
    // =========================================================================================================
    static void EliminarEstudiante(string[] Nombre, string[] Carnet, string[] FacultadesEstudiantes, string[] CarrerasEstudiantes,
                                   double[] Asistencia, double[] Nota1, double[] Nota2, double[] Nota3,
                                   ref int contadorEstudiantes)
    {
        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("                  ELIMINAR ESTUDIANTE                    ");
        Console.WriteLine("=========================================================");

        if (contadorEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados para eliminar.");
            Pausar();
            return;
        }

        Console.WriteLine("Seleccione el estudiante que desea eliminar de la lista:");
        Console.WriteLine("{0,-5} | {1,-12} | {2,-30}", "N°", "Carnet", "Nombre del Estudiante");
        Console.WriteLine(new string('-', 55));

        for (int i = 0; i < contadorEstudiantes; i++)
        {
            Console.WriteLine("{0,-5} | {1,-12} | {2,-30}", (i + 1), Carnet[i], Nombre[i]);
        }

        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine("0. Cancelar y regresar al menú");
        Console.Write($"Ingrese el número del estudiante (1 - {contadorEstudiantes}) o 0 para cancelar: ");

        int seleccion;
        if (!int.TryParse(Console.ReadLine(), out seleccion) || seleccion < 0 || seleccion > contadorEstudiantes)
        {
            Console.WriteLine("Selección no válida.");
            Pausar();
            return;
        }

        if (seleccion == 0)
        {
            Console.WriteLine("Operación cancelada.");
            Pausar();
            return;
        }

        int indiceAEliminar = seleccion - 1;

        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("                CONFIRMACIÓN DE ELIMINACIÓN              ");
        Console.WriteLine("=========================================================");
        Console.WriteLine($"Estudiante a eliminar: {Nombre[indiceAEliminar]}");
        Console.WriteLine($"Carnet:                {Carnet[indiceAEliminar]}");
        Console.WriteLine($"Carrera:               {CarrerasEstudiantes[indiceAEliminar]}");
        Console.WriteLine("---------------------------------------------------------");
        Console.Write("¿Está seguro de que desea eliminar permanentemente a este estudiante? (S/N): ");

        string confirmacion = Console.ReadLine()?.Trim().ToUpper() ?? "";

        if (confirmacion == "S" || confirmacion == "SI")
        {
            // Desplazar elementos a la izquierda para borrar el registro
            for (int i = indiceAEliminar; i < contadorEstudiantes - 1; i++)
            {
                Nombre[i] = Nombre[i + 1];
                Carnet[i] = Carnet[i + 1];
                FacultadesEstudiantes[i] = FacultadesEstudiantes[i + 1];
                CarrerasEstudiantes[i] = CarrerasEstudiantes[i + 1];
                Asistencia[i] = Asistencia[i + 1];
                Nota1[i] = Nota1[i + 1];
                Nota2[i] = Nota2[i + 1];
                Nota3[i] = Nota3[i + 1];
            }

            // Limpiar la última posición
            int ultimaPos = contadorEstudiantes - 1;
            Nombre[ultimaPos] = "";
            Carnet[ultimaPos] = "";
            FacultadesEstudiantes[ultimaPos] = "";
            CarrerasEstudiantes[ultimaPos] = "";
            Asistencia[ultimaPos] = 0;
            Nota1[ultimaPos] = 0;
            Nota2[ultimaPos] = 0;
            Nota3[ultimaPos] = 0;

            contadorEstudiantes--;

            Console.WriteLine("El estudiante ha sido eliminado de forma definitiva");
        }
        else
        {
            Console.WriteLine("Eliminación cancelada por el usuario.");
        }

        Pausar();
    }

    // Funciones auxiliares

    static string SolicitarNombre()
    {
        string nombre = "";
        bool esValido = false;

        while (!esValido)
        {
            Console.Clear();
            Console.WriteLine("--- INGRESO DE NOMBRE ---");
            Console.Write("Ingrese el nombre completo del estudiante: ");
            nombre = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío. Presione una tecla para reintentar...");
                Console.ReadKey();
                continue;
            }

            esValido = true;
            foreach (char c in nombre)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    Console.WriteLine("El nombre solo puede contener letras y espacios. Presione una tecla para reintentar...");
                    Console.ReadKey();
                    esValido = false;
                    break;
                }
            }
        }

        return nombre;
    }

    static string SolicitarCarnetUnico(string[] Carnet, int contadorEstudiantes)
    {
        string carnet = "";
        bool esValido = false;

        while (!esValido)
        {
            Console.Clear();
            Console.WriteLine("--- INGRESO DE CARNET ---");
            Console.Write("Ingrese el carnet del estudiante: ");
            carnet = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(carnet))
            {
                Console.WriteLine("El carnet no puede estar vacío. Presione una tecla para reintentar...");
                Console.ReadKey();
                continue;
            }

            // Validar que solo contenga letras y números
            bool caracteresValidos = true;
            foreach (char c in carnet)
            {
                if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                {
                    Console.WriteLine("El carnet solo puede contener letras y números. Presione una tecla para reintentar...");
                    Console.ReadKey();
                    caracteresValidos = false;
                    break;
                }
            }

            if (!caracteresValidos) continue;

            // Validar que no hayan datos repetidos
            bool yaExiste = false;
            for (int i = 0; i < contadorEstudiantes; i++)
            {
                if (string.Equals(Carnet[i], carnet, StringComparison.OrdinalIgnoreCase))
                {
                    yaExiste = true;
                    break;
                }
            }

            if (yaExiste)
            {
                Console.WriteLine($"El carnet '{carnet}' ya se encuentra registrado para otro estudiante. Ingrese un carnet diferente.");
                Console.ReadKey();
                continue;
            }

            esValido = true;
        }

        return carnet;
    }

    static string SolicitarCarnetParaModificar(string[] Carnet, int contadorEstudiantes, int posActual)
    {
        string carnet = "";
        bool esValido = false;

        while (!esValido)
        {
            Console.Clear();
            Console.WriteLine("--- MODIFICAR CARNET ---");
            Console.Write("Ingrese el nuevo carnet del estudiante: ");
            carnet = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(carnet))
            {
                Console.WriteLine("El carnet no puede estar vacío.");
                Console.ReadKey();
                continue;
            }

            bool caracteresValidos = true;
            foreach (char c in carnet)
            {
                if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                {
                    Console.WriteLine("El carnet solo puede contener letras y números.");
                    Console.ReadKey();
                    caracteresValidos = false;
                    break;
                }
            }

            if (!caracteresValidos) continue;

            // Validar duplicado con otros registros excepto la posición actual
            bool yaExiste = false;
            for (int i = 0; i < contadorEstudiantes; i++)
            {
                if (i != posActual && string.Equals(Carnet[i], carnet, StringComparison.OrdinalIgnoreCase))
                {
                    yaExiste = true;
                    break;
                }
            }

            if (yaExiste)
            {
                Console.WriteLine($"El carnet '{carnet}' ya está asignado a otro estudiante.");
                Console.ReadKey();
                continue;
            }

            esValido = true;
        }

        return carnet;
    }

    static void SolicitarFacultadYCarrera(out string facultad, out string carrera)
    {
        facultad = "";
        carrera = "";
        int opcionFacultad = 0;

        while (opcionFacultad < 1 || opcionFacultad > 4)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine("                SELECCIÓN DE FACULTAD                    ");
            Console.WriteLine("=========================================================");
            Console.WriteLine("1. Ciencias Empresariales");
            Console.WriteLine("2. Ingeniería y Arquitectura");
            Console.WriteLine("3. Ciencias y Humanidades");
            Console.WriteLine("4. Ciencias de la Salud");
            Console.Write("Seleccione una facultad (1-4): ");

            if (!int.TryParse(Console.ReadLine(), out opcionFacultad) || opcionFacultad < 1 || opcionFacultad > 4)
            {
                Console.WriteLine("Opción no válida. Presione una tecla para reintentar...");
                Console.ReadKey();
                opcionFacultad = 0;
            }
        }

        string[] listaCarrerasSeleccionada;

        switch (opcionFacultad)
        {
            case 1:
                facultad = "Ciencias Empresariales";
                listaCarrerasSeleccionada = listaCarrerasCE;
                break;
            case 2:
                facultad = "Ingeniería y Arquitectura";
                listaCarrerasSeleccionada = listaCarrerasIA;
                break;
            case 3:
                facultad = "Ciencias y Humanidades";
                listaCarrerasSeleccionada = listaCarrerasCH;
                break;
            default:
                facultad = "Ciencias de la Salud";
                listaCarrerasSeleccionada = listaCarrerasCS;
                break;
        }

        int opcionCarrera = 0;
        while (opcionCarrera < 1 || opcionCarrera > listaCarrerasSeleccionada.Length)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine($"           CARRERAS DE {facultad.ToUpper()}              ");
            Console.WriteLine("=========================================================");

            for (int i = 0; i < listaCarrerasSeleccionada.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {listaCarrerasSeleccionada[i]}");
            }

            Console.Write("Seleccione la carrera (1-{listaCarrerasSeleccionada.Length}): ");

            if (!int.TryParse(Console.ReadLine(), out opcionCarrera) || opcionCarrera < 1 || opcionCarrera > listaCarrerasSeleccionada.Length)
            {
                Console.WriteLine("Opción de carrera no válida. Presione una tecla para reintentar...");
                Console.ReadKey();
                opcionCarrera = 0;
            }
        }

        carrera = listaCarrerasSeleccionada[opcionCarrera - 1];
    }

    static double SolicitarAsistencia()
    {
        double asistencia = -1;
        while (asistencia < 0 || asistencia > 100)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine("            REGISTRO DE ASISTENCIA                       ");
            Console.WriteLine("=========================================================");
            Console.Write("Ingrese el porcentaje de asistencia (0.0% - 100.0%): ");

            if (!double.TryParse(Console.ReadLine(), out asistencia) || asistencia < 0 || asistencia > 100)
            {
                Console.WriteLine("Error: Ingrese un porcentaje válido entre 0 y 100. Presione una tecla para reintentar...");
                Console.ReadKey();
                asistencia = -1;
            }
        }

        return asistencia;
    }

    static double SolicitarNota(string mensaje)
    {
        double nota = -1;
        while (nota < 0 || nota > 10)
        {
            Console.Write(mensaje);
            if (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
            {
                Console.WriteLine("Error: La calificación debe ser un número entre 0.0 y 10.0.\n");
                nota = -1;
            }
        }

        return nota;
    }

    // Funciones de cálculo y estado del estudiante

    static double CalcularNotaFinal(double n1, double n2, double n3)
    {
        // Nota 1 (25%) + Nota 2 (25%) + Nota 3 (50%)
        return (n1 * 0.25) + (n2 * 0.25) + (n3 * 0.50);
    }

    static string ObtenerEstado(double notaFinal, double asistencia)
    {
        // Requisitos: Nota Final >= 6.0 Y Asistencia >= 75%
        if (notaFinal >= 6.0 && asistencia >= 75.0)
        {
            return "APROBADO";
        }
        else
        {
            return "REPROBADO";
        }
    }

    static void MostrarFichaEstudiante(string[] Nombre, string[] Carnet, string[] FacultadesEstudiantes, string[] CarrerasEstudiantes,
                                       double[] Asistencia, double[] Nota1, double[] Nota2, double[] Nota3,
                                       int pos)
    {
        double notaFinal = CalcularNotaFinal(Nota1[pos], Nota2[pos], Nota3[pos]);
        string estado = ObtenerEstado(notaFinal, Asistencia[pos]);

        bool cumpleAsistencia = Asistencia[pos] >= 75.0;
        bool cumpleNota = notaFinal >= 6.0;

        Console.WriteLine($"Carnet:                 {Carnet[pos]}");
        Console.WriteLine($"Nombre:                 {Nombre[pos]}");
        Console.WriteLine($"Facultad:               {FacultadesEstudiantes[pos]}");
        Console.WriteLine($"Carrera:                {CarrerasEstudiantes[pos]}");
        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine($"Asistencia:             {Asistencia[pos]:F1}% -> {(cumpleAsistencia ? "[CUMPLE (>= 75%)]" : "[NO CUMPLE (< 75%)]")}");
        Console.WriteLine($"Nota 1 (25%):           {Nota1[pos]:F2}");
        Console.WriteLine($"Nota 2 (25%):           {Nota2[pos]:F2}");
        Console.WriteLine($"Nota 3 (50%):           {Nota3[pos]:F2}");
        Console.WriteLine($"Nota Total del Ciclo:   {notaFinal:F2} -> {(cumpleNota ? "[CUMPLE (>= 6.0)]" : "[NO CUMPLE (< 6.0)]")}");
        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine($"ESTADO FINAL DEL CICLO: {estado}");

        if (estado == "REPROBADO")
        {
            Console.Write("Motivo de reprobación:  ");
            if (!cumpleNota && !cumpleAsistencia)
            {
                Console.WriteLine("No cumple con la nota mínima (6.0) ni con el porcentaje de asistencia (75%).");
            }
            else if (!cumpleNota)
            {
                Console.WriteLine("Nota final menor a 6.0.");
            }
            else
            {
                Console.WriteLine("Porcentaje de asistencia menor al 75%.");
            }
        }
        Console.WriteLine("=========================================================");
    }

    static string TruncarTexto(string texto, int maxLongitud)
    {
        if (string.IsNullOrEmpty(texto)) return "";
        if (texto.Length <= maxLongitud) return texto;
        return texto.Substring(0, maxLongitud - 3) + "...";
    }

    static void Pausar()
    {
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}