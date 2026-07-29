using System;
namespace UnicaesGestionAcademica
{
    public struct Estudiante
    {
        public bool activo;
        public string carnet;
        public string nombre;
        public int edad;
        public char genero;
        public string facultad;
        public string carrera;

        public int numMaterias;
        public string[] materias;
        public float[,] notas;
        public int[,] asistencias;

        public float promedioGeneral;
        public float porcentajeAsistencia;
        public bool aprobadoFinal;
    }

    class Program
    {
        const int MAX_ESTUDIANTES = 500;
        const int MAX_ESTUDIANTES_CARRERA = 50;
        const int MAX_MATERIAS = 4;
        const int EVALUACIONES = 3;

        static void Main(string[] args)
        {
            Estudiante[] lista = new Estudiante[MAX_ESTUDIANTES];
            int totalEstudiantes = 0;

            InicializarBaseDatos(ref lista);
            CargarDatosPrueba(ref lista, ref totalEstudiantes);

            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("   SISTEMA DE GESTION ACADEMICA INTEGRIDOR - UNICAES");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Registrar nuevo estudiante");
                Console.WriteLine("2. Buscar estudiante por Carnet");
                Console.WriteLine("3. Modificar notas y asistencias");
                Console.WriteLine("4. Eliminar estudiante (CRUD)");
                Console.WriteLine("5. Generar Reportes Estadisticos Completos");
                Console.WriteLine("6. Mostrar todos los estudiantes registrados");
                Console.WriteLine("7. Salir");
                Console.WriteLine("==================================================");

                opcion = LeerInt("Seleccione una opcion: ", 1, 7);

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        RegistrarEstudiante(ref lista, ref totalEstudiantes);
                        Pausar();
                        break;
                    case 2:
                        Console.Clear();
                        string c = LeerCadena("Ingrese Carnet a buscar: ");
                        int idx = BuscarPorCarnet(lista, totalEstudiantes, c);
                        if (idx != -1) MostrarEstudiante(lista[idx]);
                        else Console.WriteLine("Estudiante no encontrado.");
                        Pausar();
                        break;
                    case 3:
                        Console.Clear();
                        ModificarEstudiante(ref lista, totalEstudiantes);
                        Pausar();
                        break;
                    case 4:
                        Console.Clear();
                        EliminarEstudiante(ref lista, ref totalEstudiantes);
                        Pausar();
                        break;
                    case 5:
                        Console.Clear();
                        GenerarReportes(lista, totalEstudiantes);
                        Pausar();
                        break;
                    case 6:
                        Console.Clear();
                        MostrarTodosEstudiantes(lista, totalEstudiantes);
                        Pausar();
                        break;
                    case 7:
                        Console.Clear();
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                }
            } while (opcion != 7);
        }

        static string LeerCadena(string mensaje)
        {
            string entrada;
            do
            {
                Console.Write(mensaje);
                entrada = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(entrada))
                {
                    Console.WriteLine("Error: El campo no puede estar vacio.");
                }
            } while (string.IsNullOrWhiteSpace(entrada));
            return entrada.Trim().ToUpper();
        }

        static string LeerNombre(string mensaje)
        {
            string entrada;
            bool invalido;
            do
            {
                invalido = false;
                Console.Write(mensaje);
                entrada = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(entrada))
                {
                    Console.WriteLine("Error: El campo no puede estar vacio.");
                    invalido = true;
                }
                else
                {
                    for (int i = 0; i < entrada.Length; i++)
                    {
                        char c = entrada[i];
                        if (!char.IsLetter(c) && c != ' ')
                        {
                            invalido = true;
                            break;
                        }
                    }

                    if (invalido)
                    {
                        Console.WriteLine("Error: El nombre solo puede contener letras y espacios.");
                    }
                }
            } while (invalido);
            return entrada.Trim().ToUpper();
        }

        static int LeerInt(string mensaje, int min, int max)
        {
            int valor;
            bool exito;
            do
            {
                Console.Write(mensaje);
                exito = int.TryParse(Console.ReadLine(), out valor);
                if (!exito || valor < min || valor > max)
                {
                    Console.WriteLine($"Error: Ingrese un numero valido entre {min} y {max}.");
                }
            } while (!exito || valor < min || valor > max);
            return valor;
        }

        static float LeerFloat(string mensaje, float min, float max)
        {
            float valor;
            bool exito;
            do
            {
                Console.Write(mensaje);
                exito = float.TryParse(Console.ReadLine(), out valor);
                if (!exito || valor < min || valor > max)
                {
                    Console.WriteLine($"Error: Ingrese una nota valida entre {min:F1} y {max:F1}.");
                }
            } while (!exito || valor < min || valor > max);
            return valor;
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void InicializarBaseDatos(ref Estudiante[] lista)
        {
            for (int i = 0; i < MAX_ESTUDIANTES; i++)
            {
                lista[i].activo = false;
                lista[i].materias = new string[MAX_MATERIAS];
                lista[i].notas = new float[MAX_MATERIAS, EVALUACIONES];
                lista[i].asistencias = new int[MAX_MATERIAS, EVALUACIONES];
            }
        }

        static void CalcularMetricasEstudiante(ref Estudiante e)
        {
            float sumaNotasGeneral = 0;
            int totalNotas = e.numMaterias * EVALUACIONES;
            int sumaAsistencias = 0;

            for (int m = 0; m < e.numMaterias; m++)
            {
                for (int p = 0; p < EVALUACIONES; p++)
                {
                    sumaNotasGeneral += e.notas[m, p];
                    sumaAsistencias += e.asistencias[m, p];
                }
            }

            e.promedioGeneral = sumaNotasGeneral / totalNotas;
            int maximoAsistenciasPosibles = e.numMaterias * EVALUACIONES * 10;
            e.porcentajeAsistencia = ((float)sumaAsistencias / maximoAsistenciasPosibles) * 100.0f;

            if (e.promedioGeneral >= 6.0f && e.porcentajeAsistencia >= 75.0f)
            {
                e.aprobadoFinal = true;
            }
            else
            {
                e.aprobadoFinal = false;
            }
        }

        static int BuscarPorCarnet(Estudiante[] lista, int total, string carnet)
        {
            for (int i = 0; i < total; i++)
            {
                if (lista[i].activo && lista[i].carnet == carnet)
                {
                    return i;
                }
            }
            return -1;
        }

        static int ContarAlumnosPorCarrera(Estudiante[] lista, int total, string carrera)
        {
            int contador = 0;
            for (int i = 0; i < total; i++)
            {
                if (lista[i].activo && lista[i].carrera == carrera)
                {
                    contador++;
                }
            }
            return contador;
        }

        static string SeleccionarFacultad()
        {
            Console.WriteLine("\n--- SELECCION DE FACULTAD ---");
            Console.WriteLine("1. Ingenieria y Arquitectura");
            Console.WriteLine("2. Ciencias de la Salud");
            Console.WriteLine("3. Ciencias Empresariales");
            Console.WriteLine("4. Ciencias y Humanidades");

            int op = LeerInt("Seleccione la Facultad (1-4): ", 1, 4);

            if (op == 1) return "INGENIERIA Y ARQUITECTURA";
            if (op == 2) return "CIENCIAS DE LA SALUD";
            if (op == 3) return "CIENCIAS EMPRESARIALES";
            return "CIENCIAS Y HUMANIDADES";
        }

        static string SeleccionarCarrera(string facultad)
        {
            Console.WriteLine($"\n--- SELECCION DE CARRERA ({facultad}) ---");
            if (facultad == "INGENIERIA Y ARQUITECTURA")
            {
                Console.WriteLine("1. Ingenieria en Desarrollo de Software");
                Console.WriteLine("2. Ingenieria en Sistemas Informaticos");
                Console.WriteLine("3. Ingenieria Industrial");
                Console.WriteLine("4. Arquitectura");
                int op = LeerInt("Seleccione la Carrera (1-4): ", 1, 4);
                if (op == 1) return "INGENIERIA EN DESARROLLO DE SOFTWARE";
                if (op == 2) return "INGENIERIA EN SISTEMAS INFORMATICOS";
                if (op == 3) return "INGENIERIA INDUSTRIAL";
                return "ARQUITECTURA";
            }
            else if (facultad == "CIENCIAS DE LA SALUD")
            {
                Console.WriteLine("1. Doctorado en Medicina");
                Console.WriteLine("2. Licenciatura en Enfermeria");
                int op = LeerInt("Seleccione la Carrera (1-2): ", 1, 2);
                if (op == 1) return "DOCTORADO EN MEDICINA";
                return "LICENCIATURA EN ENFERMERIA";
            }
            else if (facultad == "CIENCIAS EMPRESARIALES")
            {
                Console.WriteLine("1. Licenciatura en Administracion de Empresas");
                Console.WriteLine("2. Licenciatura en Contaduria Publica");
                Console.WriteLine("3. Licenciatura en Mercadeo");
                int op = LeerInt("Seleccione la Carrera (1-3): ", 1, 3);
                if (op == 1) return "ADMINISTRACION DE EMPRESAS";
                if (op == 2) return "CONTADURIA PUBLICA";
                return "MERCADEO";
            }
            else
            {
                Console.WriteLine("1. Licenciatura en Ciencias de la Educacion");
                Console.WriteLine("2. Licenciatura en Diseno Grafico");
                Console.WriteLine("3. Licenciatura en Idioma Ingles");
                int op = LeerInt("Seleccione la Carrera (1-3): ", 1, 3);
                if (op == 1) return "CIENCIAS DE LA EDUCACION";
                if (op == 2) return "DISENO GRAFICO";
                return "IDIOMA INGLES";
            }
        }

        static void RegistrarEstudiante(ref Estudiante[] lista, ref int total)
        {
            if (total >= MAX_ESTUDIANTES)
            {
                Console.WriteLine("Error: Limite global de estudiantes alcanzado.");
                return;
            }

            Console.WriteLine("--- REGISTRO DE ESTUDIANTE (Ciclo IV) ---");

            string facultadTemp = SeleccionarFacultad();
            string carreraTemp = SeleccionarCarrera(facultadTemp);

            if (ContarAlumnosPorCarrera(lista, total, carreraTemp) >= MAX_ESTUDIANTES_CARRERA)
            {
                Console.WriteLine($"\nError: Limite de estudiantes (50) para {carreraTemp} alcanzado.");
                return;
            }

            Estudiante e = new Estudiante();
            e.facultad = facultadTemp;
            e.carrera = carreraTemp;
            e.materias = new string[MAX_MATERIAS];
            e.notas = new float[MAX_MATERIAS, EVALUACIONES];
            e.asistencias = new int[MAX_MATERIAS, EVALUACIONES];

            Console.WriteLine("\n--- DATOS PERSONALES ---");
            e.carnet = LeerCadena("Carnet: ");
            if (BuscarPorCarnet(lista, total, e.carnet) != -1)
            {
                Console.WriteLine("Error: El carnet ya se encuentra registrado.");
                return;
            }

            e.nombre = LeerNombre("Nombre Completo: ");
            e.edad = LeerInt("Edad (17 - 80): ", 17, 80);

            do
            {
                Console.Write("Genero (M/F): ");
                string g = Console.ReadLine()!.ToUpper();
                e.genero = g.Length > 0 ? g[0] : ' ';
                if (e.genero != 'M' && e.genero != 'F') Console.WriteLine("Error: Solo se admite M o F.");
            } while (e.genero != 'M' && e.genero != 'F');

            Console.WriteLine("\n--- DATOS ACADEMICOS ---");
            e.numMaterias = LeerInt("Numero de materias a inscribir (3 - 4): ", 3, 4);

            for (int m = 0; m < e.numMaterias; m++)
            {
                e.materias[m] = LeerCadena($"  Nombre Materia {m + 1}: ");

                for (int p = 0; p < EVALUACIONES; p++)
                {
                    e.notas[m, p] = LeerFloat($"    Nota Periodo {p + 1} (0.0 - 10.0): ", 0.0f, 10.0f);
                    e.asistencias[m, p] = LeerInt($"    Asistencias Periodo {p + 1} (0 - 10): ", 0, 10);
                }
            }

            e.activo = true;
            CalcularMetricasEstudiante(ref e);

            lista[total] = e;
            total++;
            Console.WriteLine("\nEstudiante registrado exitosamente.");
        }

        static void MostrarEstudiante(Estudiante e)
        {
            Console.WriteLine("\n --------------------------------------------------");
            Console.WriteLine($" CARNET: {e.carnet,-12} | NOMBRE: {e.nombre}");
            Console.WriteLine($" EDAD: {e.edad,-14} | GENERO: {e.genero}");
            Console.WriteLine($" FACULTAD: {e.facultad}");
            Console.WriteLine($" CARRERA: {e.carrera}");
            Console.WriteLine($" PROMEDIO GENERAL : {e.promedioGeneral:F2}");
            Console.WriteLine($" ASISTENCIA TOTAL : {e.porcentajeAsistencia:F2}%");

            Console.Write(" ESTADO FINAL     : ");
            if (e.aprobadoFinal)
                Console.WriteLine("APROBADO");
            else if (e.promedioGeneral >= 6.0f)
                Console.WriteLine("REPROBADO (Fallo por Asistencia)");
            else
                Console.WriteLine("REPROBADO (Fallo por Notas)");

            Console.WriteLine(" DETALLE POR MATERIAS:");
            for (int m = 0; m < e.numMaterias; m++)
            {
                Console.Write($"  * {e.materias[m],-20} -> Notas: [");
                for (int p = 0; p < EVALUACIONES; p++)
                {
                    Console.Write($"{e.notas[m, p]:F1}" + (p < 2 ? ", " : ""));
                }
                int sumA = 0;
                for (int p = 0; p < EVALUACIONES; p++) sumA += e.asistencias[m, p];
                Console.WriteLine($"] | Asist: {sumA}/30");
            }
            Console.WriteLine(" --------------------------------------------------");
        }

        static void MostrarTodosEstudiantes(Estudiante[] lista, int total)
        {
            if (total == 0)
            {
                Console.WriteLine("No hay estudiantes registrados actualmente.");
                return;
            }

            Console.WriteLine("=====================================================================================");
            Console.WriteLine("                        [ LISTADO GENERAL DE ESTUDIANTES ]                           ");
            Console.WriteLine("=====================================================================================");
            Console.WriteLine($"{"CARNET",-10} | {"NOMBRE",-20} | {"CARRERA",-30} | {"ESTADO",-15}");
            Console.WriteLine("-------------------------------------------------------------------------------------");

            for (int i = 0; i < total; i++)
            {
                if (lista[i].activo)
                {
                    string estado = lista[i].aprobadoFinal ? "APROBADO" : "REPROBADO";
                    string cNombre = lista[i].nombre.Length > 20 ? lista[i].nombre.Substring(0, 17) + "..." : lista[i].nombre;
                    string cCarrera = lista[i].carrera.Length > 30 ? lista[i].carrera.Substring(0, 27) + "..." : lista[i].carrera;

                    Console.WriteLine($"{lista[i].carnet,-10} | {cNombre,-20} | {cCarrera,-30} | {estado,-15}");
                }
            }
            Console.WriteLine("=====================================================================================");
        }

        static void ModificarEstudiante(ref Estudiante[] lista, int total)
        {
            string carnet = LeerCadena("Ingrese el carnet del estudiante a modificar: ");
            int idx = BuscarPorCarnet(lista, total, carnet);

            if (idx == -1)
            {
                Console.WriteLine("Estudiante no encontrado.");
                return;
            }

            Console.WriteLine($"\nModificando notas y asistencia para: {lista[idx].nombre}");
            for (int m = 0; m < lista[idx].numMaterias; m++)
            {
                Console.WriteLine($"Materia: {lista[idx].materias[m]}");
                for (int p = 0; p < EVALUACIONES; p++)
                {
                    lista[idx].notas[m, p] = LeerFloat($"  Nueva Nota Periodo {p + 1} (0.0 - 10.0): ", 0.0f, 10.0f);
                    lista[idx].asistencias[m, p] = LeerInt($"  Nuevas Asistencias P{p + 1} (0 - 10): ", 0, 10);
                }
            }

            CalcularMetricasEstudiante(ref lista[idx]);
            Console.WriteLine("\nNotas y asistencias actualizadas con exito.");
        }

        static void EliminarEstudiante(ref Estudiante[] lista, ref int total)
        {
            string carnet = LeerCadena("Ingrese carnet a eliminar: ");
            int idx = BuscarPorCarnet(lista, total, carnet);

            if (idx == -1)
            {
                Console.WriteLine("Estudiante no encontrado.");
                return;
            }

            for (int i = idx; i < total - 1; i++)
            {
                lista[i] = lista[i + 1];
            }
            lista[total - 1].activo = false;
            total--;
            Console.WriteLine("Estudiante eliminado correctamente.");
        }

        static void OrdenarRanking(ref Estudiante[] copia, int total)
        {
            for (int i = 0; i < total - 1; i++)
            {
                for (int j = 0; j < total - i - 1; j++)
                {
                    bool cambiar = false;

                    if (copia[j].promedioGeneral < copia[j + 1].promedioGeneral)
                    {
                        cambiar = true;
                    }
                    else if (copia[j].promedioGeneral == copia[j + 1].promedioGeneral)
                    {
                        if (copia[j].porcentajeAsistencia < copia[j + 1].porcentajeAsistencia)
                        {
                            cambiar = true;
                        }
                    }

                    if (cambiar)
                    {
                        Estudiante temp = copia[j];
                        copia[j] = copia[j + 1];
                        copia[j + 1] = temp;
                    }
                }
            }
        }

        static void GenerarReportes(Estudiante[] lista, int total)
        {
            if (total == 0)
            {
                Console.WriteLine("No hay estudiantes registrados en el sistema para hacer reportes.");
                return;
            }

            Estudiante[] copia = new Estudiante[total];
            for (int i = 0; i < total; i++) copia[i] = lista[i];
            OrdenarRanking(ref copia, total);

            GenerarBloqueReporte(copia, total, "UNIVERSIDAD", "UNICAES");

            string[] facultades = new string[total];
            int numFacultades = 0;

            for (int i = 0; i < total; i++)
            {
                bool existe = false;
                for (int j = 0; j < numFacultades; j++)
                {
                    if (facultades[j] == copia[i].facultad) existe = true;
                }
                if (!existe)
                {
                    facultades[numFacultades] = copia[i].facultad;
                    numFacultades++;
                }
            }

            for (int f = 0; f < numFacultades; f++)
            {
                GenerarBloqueReporte(copia, total, "FACULTAD", facultades[f]);
            }

            string[] carreras = new string[total];
            int numCarreras = 0;

            for (int i = 0; i < total; i++)
            {
                bool existe = false;
                for (int j = 0; j < numCarreras; j++)
                {
                    if (carreras[j] == copia[i].carrera) existe = true;
                }
                if (!existe)
                {
                    carreras[numCarreras] = copia[i].carrera;
                    numCarreras++;
                }
            }

            for (int c = 0; c < numCarreras; c++)
            {
                GenerarBloqueReporte(copia, total, "CARRERA", carreras[c]);
            }
        }

        static void GenerarBloqueReporte(Estudiante[] copia, int total, string ambito, string valorAmbito)
        {
            int count = 0, hombres = 0, mujeres = 0;
            int aprobados = 0, reprobadosNotas = 0, reprobadosAsist = 0;
            float sumaNotas = 0, notaAlta = -1f, notaBaja = 11f;

            Estudiante mejor = new Estudiante();
            Estudiante peor = new Estudiante();
            bool primero = true;

            for (int i = 0; i < total; i++)
            {
                bool aplicar = false;
                if (ambito == "UNIVERSIDAD") aplicar = true;
                else if (ambito == "FACULTAD" && copia[i].facultad == valorAmbito) aplicar = true;
                else if (ambito == "CARRERA" && copia[i].carrera == valorAmbito) aplicar = true;

                if (aplicar)
                {
                    count++;
                    sumaNotas += copia[i].promedioGeneral;

                    if (copia[i].genero == 'M') hombres++;
                    else if (copia[i].genero == 'F') mujeres++;

                    if (copia[i].aprobadoFinal) aprobados++;
                    else
                    {
                        if (copia[i].promedioGeneral >= 6.0f && copia[i].porcentajeAsistencia < 75.0f)
                            reprobadosAsist++;
                        else
                            reprobadosNotas++;
                    }

                    if (copia[i].promedioGeneral > notaAlta) notaAlta = copia[i].promedioGeneral;
                    if (copia[i].promedioGeneral < notaBaja) notaBaja = copia[i].promedioGeneral;

                    if (primero) { mejor = copia[i]; primero = false; }
                    peor = copia[i];
                }
            }

            if (count == 0) return;

            Console.WriteLine("=======================================================");
            Console.WriteLine($" [ REPORTE DE {ambito}: {valorAmbito} ]");
            Console.WriteLine("=======================================================");

            Console.WriteLine("\n  [1] ESTADISTICAS POBLACIONALES");
            Console.WriteLine($"      Total de Alumnos     : {count}");
            Console.WriteLine($"      > Hombres            : {hombres}");
            Console.WriteLine($"      > Mujeres            : {mujeres}");

            Console.WriteLine("\n  [2] RENDIMIENTO ACADEMICO GENERAL");
            Console.WriteLine($"      Promedio Global      : {(sumaNotas / count):F2}");
            Console.WriteLine($"      Nota Mas Alta        : {notaAlta:F2}");
            Console.WriteLine($"      Nota Mas Baja        : {notaBaja:F2}");

            int totalReprobados = reprobadosNotas + reprobadosAsist;
            Console.WriteLine("\n  [3] INDICE DE APROBACION Y REPROBACION");
            Console.WriteLine($"      Aprobados            : {aprobados} ({(aprobados * 100.0f / count):F2}%)");
            Console.WriteLine($"      Reprobados Totales   : {totalReprobados} ({(totalReprobados * 100.0f / count):F2}%)");
            Console.WriteLine($"        - Por malas Notas  : {reprobadosNotas}");
            Console.WriteLine($"        - Por inasistencia : {reprobadosAsist}");

            Console.WriteLine("\n  [4] ESTUDIANTES DESTACADOS Y EN RIESGO");
            Console.WriteLine($"      MEJOR : {mejor.nombre,-20} | Prom: {mejor.promedioGeneral:F2} | Asist: {mejor.porcentajeAsistencia:F2}%");
            Console.WriteLine($"      PEOR  : {peor.nombre,-20} | Prom: {peor.promedioGeneral:F2} | Asist: {peor.porcentajeAsistencia:F2}%");

            Console.WriteLine("\n  [5] TOP 3 ACADEMICO");
            int mostrados = 0;
            for (int i = 0; i < total && mostrados < 3; i++)
            {
                bool aplicar = false;
                if (ambito == "UNIVERSIDAD") aplicar = true;
                else if (ambito == "FACULTAD" && copia[i].facultad == valorAmbito) aplicar = true;
                else if (ambito == "CARRERA" && copia[i].carrera == valorAmbito) aplicar = true;

                if (aplicar)
                {
                    Console.WriteLine($"      {mostrados + 1}. {copia[i].nombre,-22} | Prom: {copia[i].promedioGeneral:F2} | Asist: {copia[i].porcentajeAsistencia:F2}%");
                    mostrados++;
                }
            }

            if (ambito == "CARRERA")
            {
                Console.WriteLine($"\n  [6] RANKING COMPLETO DE CARRERA");
                int rank = 1;
                for (int i = 0; i < total; i++)
                {
                    if (copia[i].carrera == valorAmbito)
                    {
                        Console.WriteLine($"      {rank}. {copia[i].nombre,-22} | Prom: {copia[i].promedioGeneral:F2} | Asist: {copia[i].porcentajeAsistencia:F2}%");
                        rank++;
                    }
                }
            }
            Console.WriteLine("=======================================================\n");
        }

        static void CargarDatosPrueba(ref Estudiante[] lista, ref int total)
        {
            lista[0].activo = true;
            lista[0].carnet = "2024001";
            lista[0].nombre = "CARLOS PEREZ";
            lista[0].edad = 21;
            lista[0].genero = 'M';
            lista[0].facultad = "INGENIERIA Y ARQUITECTURA";
            lista[0].carrera = "INGENIERIA EN DESARROLLO DE SOFTWARE";
            lista[0].numMaterias = 3;
            lista[0].materias[0] = "PROGRAMACION I";
            lista[0].materias[1] = "BASE DE DATOS";
            lista[0].materias[2] = "MATEMATICA I";
            for (int m = 0; m < 3; m++)
            {
                for (int p = 0; p < 3; p++)
                {
                    lista[0].notas[m, p] = 8.5f;
                    lista[0].asistencias[m, p] = 9;
                }
            }
            CalcularMetricasEstudiante(ref lista[0]);

            lista[1].activo = true;
            lista[1].carnet = "2024002";
            lista[1].nombre = "MARIA RODRIGUEZ";
            lista[1].edad = 20;
            lista[1].genero = 'F';
            lista[1].facultad = "INGENIERIA Y ARQUITECTURA";
            lista[1].carrera = "INGENIERIA EN SISTEMAS INFORMATICOS";
            lista[1].numMaterias = 3;
            lista[1].materias[0] = "PROGRAMACION I";
            lista[1].materias[1] = "BASE DE DATOS";
            lista[1].materias[2] = "MATEMATICA I";
            for (int m = 0; m < 3; m++)
            {
                for (int p = 0; p < 3; p++)
                {
                    lista[1].notas[m, p] = 8.5f;
                    lista[1].asistencias[m, p] = 2;
                }
            }
            CalcularMetricasEstudiante(ref lista[1]);

            lista[2].activo = true;
            lista[2].carnet = "2024003";
            lista[2].nombre = "JUAN GOMEZ";
            lista[2].edad = 22;
            lista[2].genero = 'M';
            lista[2].facultad = "CIENCIAS DE LA SALUD";
            lista[2].carrera = "DOCTORADO EN MEDICINA";
            lista[2].numMaterias = 3;
            lista[2].materias[0] = "ANATOMIA";
            lista[2].materias[1] = "BIOLOGIA";
            lista[2].materias[2] = "QUIMICA";
            for (int m = 0; m < 3; m++)
            {
                for (int p = 0; p < 3; p++)
                {
                    lista[2].notas[m, p] = 7.0f;
                    lista[2].asistencias[m, p] = 8;
                }
            }
            CalcularMetricasEstudiante(ref lista[2]);

            total = 3;
        }
    }
}