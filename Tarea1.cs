//Ejercicios con if / else (Condiciones lógicas y rangos)
//1. Control de acceso por edad
//Un sistema de seguridad automatizado debe validar la edad de un usuario al intentar ingresar a un establecimiento. Si la persona tiene 18 años o más, el sistema le permite el acceso mostrando un mensaje de bienvenida; en caso contrario, deniega la entrada con un mensaje de restricción.

//using System.Xml;

//int edad;
//Console.Write("Cual es tu edad :");
//edad = int.Parse(Console.ReadLine());

//if (edad >= 18)
//{
//    Console.WriteLine("Bienvenido");
//}
//else
//{
//    Console.WriteLine("Acceso denegado");
//}



//2. Sistema de calificaciones escolares
//Una plataforma educativa evalúa el desempeño de los alumnos mediante una nota numérica. Si la calificación obtenida es igual o mayor a 60, el programa declara al estudiante como "Aprobado"; de lo contrario, el estado del alumno se reporta como "Reprobado".

//Console.WriteLine("______Sistema de calificaciones escolares______0 ");
//int nota;
//Console.WriteLine("Ingrese la nota");
//nota = int.Parse(Console.ReadLine());

//if (nota >= 60)
//{
//    Console.WriteLine("Aproado");
//}
//else
//{
//    Console.WriteLine("Reprobado");
//}



//3. Verificador de números pares e impares
//Una herramienta de análisis matemático recibe un número entero por parte del usuario. El programa determina si dicho número es divisible exactamente entre dos, clasificándolo y mostrándolo como "Número Par", o como "Número Impar" si tiene un residuo.

//int numero;
//Console.WriteLine("Ingrese el numero : ");
//numero = int.Parse(Console.ReadLine());

//if (numero % 2 == 0)
//{
//    Console.WriteLine("El numero es par");
//}
//else
//{
//    Console.WriteLine("El numero no es par");
//}


//4. Simulador de cajero automático (Fondo suficiente)
//Un cliente solicita retirar una cantidad específica de dinero en efectivo de su cuenta bancaria. El sistema evalúa el monto solicitado contra el saldo disponible: si el saldo es igual o mayor a la solicitud, se autoriza la transacción y se descuenta el dinero; si no, se cancela la operación por "Fondos Insuficientes".

//using System.Reflection.Metadata;

//double saldo;
//double retiro;

//Console.WriteLine("Cual es su saldo_ ");
//saldo = double.Parse(Console.ReadLine());

//Console.WriteLine("Cual es el monto que desea retirar : ");
//retiro = double.Parse(Console.ReadLine());

//if (saldo >= retiro)
//{
//    saldo -= retiro;
//    Console.WriteLine("Transancion Completada");
//    Console.WriteLine(saldo);
//}
//else
//{
//    Console.WriteLine("No se pudo hacer posible su transacion");
//}


//5. Clasificador de temperatura ambiental
//Un dispositivo meteorológico toma la temperatura actual en grados Celsius. Si la temperatura es estrictamente menor a 15°C, el sistema activa la alerta de "Clima Frío"; si la temperatura está entre 15°C y 28°C inclusive, muestra "Clima Templado"; y si supera los 28°C, activa la alerta de "Clima Cálido".


//double clima;
//Console.WriteLine("Ingrese la temperatura actual : ");
//clima = double.Parse(Console.ReadLine());

//if (clima < 15)
//{
//    Console.WriteLine("Clima Frio");
//}
//else if (clima >= 15 && clima <= 28)
//{
//    Console.WriteLine("Clima Templado");
//}
//else
//{
//    Console.WriteLine("Clima Calido");
//}




//Ejercicios con switch (Opciones discretas y menús)
//6. Selector de días de la semana
//Un calendario digital recibe un número entero del 1 al 7 introducido por el usuario. El programa traduce ese número al nombre del día correspondiente (donde 1 es Lunes y 7 es Domingo). Si el usuario ingresa un número fuera de ese rango, el sistema muestra un mensaje indicando que el día es inválido.

//int dia;
//Console.WriteLine("Ingrese el numeor de dia de la semana");
//dia = int.Parse(Console.ReadLine());

//switch (dia)
//{
//    case 1:
//        Console.WriteLine("Lunes");
//        break;
//    case 2:
//        Console.WriteLine("Marte");
//        break;
//    case 3:
//        Console.WriteLine("Miercoles");
//        break;
//    case 4:
//        Console.WriteLine("Jueves");
//        break;
//    case 5:
//        Console.WriteLine("viernes");
//        break;
//    case 6:
//        Console.WriteLine("Sabado , dia del se;or");
//        break;
//    case 7:
//        Console.WriteLine("domingo");
//        break;
//    default:
//        Console.WriteLine("Dia invalido");
//        break;
//}


//7. Calculadora básica de operaciones
//Un usuario ingresa dos números y un símbolo de operación matemática (+, -, *, /). El programa evalúa el símbolo seleccionado para ejecutar exclusivamente la operación correspondiente entre ambos números y mostrar el resultado en pantalla.

//int n1;
//int n2;
//char operador;
//double resultado;


//Console.WriteLine("Ingrese el primer numero");
//n1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo numero");
//n2 = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el simbolde la opracion");
//operador = char.Parse(Console.ReadLine());

//switch (operador)
//{
//    case '+':
//        resultado = n1 + n2;
//        Console.WriteLine(resultado);
//        break;
//    case '-':
//        resultado = n1 - n2;
//        Console.WriteLine(resultado);
//        break;
//    case '*':
//        resultado = n1 * n2;
//        Console.WriteLine(resultado);
//        break;
//    case '/':
//        resultado = n1 / n2;
//        Console.WriteLine(resultado);
//        break;
//    default:
//        Console.WriteLine("invalido");
//        break;
//}





//8. Conversor de tipo de usuario (Roles de sistema)
//Una plataforma web lee el tipo de rol de un usuario mediante una letra clave (A para Administrador, E para Editor, A para Autor, L para Lector). Dependiendo de la letra, el sistema despliega en pantalla los permisos específicos asignados a ese rol. Si la letra no coincide, se asigna el rol de "Invitado".


//char rol;

//Console.WriteLine("Ingrese su rol del sistema : ");
//rol = char.Parse(Console.ReadLine());

//switch (rol)
//{
//    case 'A':
//        Console.WriteLine("Administrador");
//        Console.WriteLine("Permisos:");
//        Console.WriteLine("- Crear usuarios");
//        Console.WriteLine("- Modificar usuarios");
//        Console.WriteLine("- Eliminar usuarios");
//        Console.WriteLine("- Acceso total al sistema");
//        break;
//    case 'E':
//        Console.WriteLine("Editor");
//        Console.WriteLine("Permisos:");
//        Console.WriteLine("- Editar contenido");
//        Console.WriteLine("- Publicar contenido");
//        Console.WriteLine("- Actualizar informacion");
//        break;
//    case 'T':
//        Console.WriteLine("Autor");
//        Console.WriteLine("Permisos:");
//        Console.WriteLine("- Crear articulos");
//        Console.WriteLine("- Guardar borradores");
//        Console.WriteLine("- Enviar contenido para revision");
//        break;
//    case 'L':
//        Console.WriteLine("Lector");
//        Console.WriteLine("Permisos:");
//        Console.WriteLine("- Ver contenido");
//        Console.WriteLine("- Descargar documentos");
//        Console.WriteLine("- Realizar consultas");
//        break;

//    default:
//        Console.WriteLine("Invitado");
//        Console.WriteLine("Permisos:");
//        Console.WriteLine("- Acceso limitado");
//        Console.WriteLine("- Visualizar informacion publica");
//        break;

//}



//9. Dispensador automático de bebidas
//Una máquina de autoservicio ofrece un menú con cuatro opciones de productos (1: Café, 2: Té, 3: Chocolate, 4: Capuchino). Al presionar el número de la opción, la máquina muestra el precio del producto seleccionado. Si se presiona cualquier otro número, informa que la opción no está disponible.


int opcion;

Console.WriteLine("......Menu de opciones......");
Console.WriteLine("1.Cafe");
Console.WriteLine("2.Te");
Console.WriteLine("3.Chocolate");
Console.WriteLine("4.capuchino");

Console.WriteLine("Ingrese una opcion: ");
opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
    case 1:
        Console.WriteLine("50");
        break;
    case 2:
        Console.WriteLine("30");
        break;
    case 3:
        Console.WriteLine("65");
        break;
    case 4:
        Console.WriteLine("250");
        break;
    default:
        Console.WriteLine("No esta disponible");
        break;
}


//10. Identificador de estaciones del año por mes
//Un sistema de jardinería automatizado recibe el nombre de un mes del año en texto (por ejemplo: "Enero", "Julio", "Octubre"). El programa evalúa el mes para determinar y mostrar a qué estación del año pertenece, agrupando los meses correspondientes a cada periodo.


string mes;

Console.Write("Ingrese un mes: ");
mes = Console.ReadLine().ToLower();

switch (mes)
{
    case "diciembre":
    case "enero":
    case "febrero":
        Console.WriteLine("Invierno");
        break;

    case "marzo":
    case "abril":
    case "mayo":
        Console.WriteLine("Primavera");
        break;

    case "junio":
    case "julio":
    case "agosto":
        Console.WriteLine("Verano");
        break;

    case "septiembre":
    case "octubre":
    case "noviembre":
        Console.WriteLine("Otoño");
        break;

    default:
        Console.WriteLine("Mes no válido");
        break;
}