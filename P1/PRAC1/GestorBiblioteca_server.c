#include "GestorBiblioteca.h"
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <stdbool.h>
#include <time.h>

TLibro *Biblioteca=NULL; //Vector dinámico de libros
int NumLibros=0;  //Número de libros almacenados en el vector dinámico.
int Tama=0;  //Tamaño del vector dinámico. El incremento será por bloques de 4 libros.
int IdAdmin=-1; //Identificador de Administración enviado al usuario.
Cadena NomFichero=""; //Nombre del último fichero binario que se ha cargado en memoria.
int CampoOrdenacion=0; //Campo de ordenación por que se ordenarán los libros.

/*Función que devuelve TRUE si el libro de la posición P1 está antes que el libro de la posición P2 comparándolo  
 mediante el Campo especificado */
bool_t EsMenor(int P1, int P2, int Campo)
{
	bool_t salida=FALSE;
	TLibro L1=Biblioteca[P1];
	TLibro L2=Biblioteca[P2];
	
	switch(Campo)
	{
		case 0: salida=strcmp(L1.Isbn,L2.Isbn)<0?TRUE:FALSE;
				break; 
		case 1: salida=strcmp(L1.Titulo,L2.Titulo)<0?TRUE:FALSE;
				break; 
		case 2: salida=strcmp(L1.Autor,L2.Autor)<0?TRUE:FALSE;
				break; 
		case 3: salida=L1.Anio<L2.Anio?TRUE:FALSE;
				break; 
		case 4: salida=strcmp(L1.Pais,L2.Pais)<0?TRUE:FALSE;
				break; 
		case 5: salida=strcmp(L1.Idioma,L2.Idioma)<0?TRUE:FALSE;
				break; 
		case 6: salida=L1.NoLibros<L2.NoLibros?TRUE:FALSE;
				break; 
		case 7: salida=L1.NoPrestados<L2.NoPrestados?TRUE:FALSE;
				break; 
		case 8: salida=L1.NoListaEspera<L2.NoListaEspera?TRUE:FALSE;
				break; 
	}
	return salida;
}

// funcion auxiliar q ordena el vector de libros (para eso use el algoritmo de burbuja)
// no es el mas eficiente pero para mi es el mas sencillo de implementar 
void OrdenarVector(int Campo)
{
	TLibro temp;

	for (int i = 0; i < NumLibros - 1; i++) {
		for (int j = i + 1; j < NumLibros; j++) {
			if (EsMenor(j, i, Campo)) {

				temp = Biblioteca[i];
				Biblioteca[i] = Biblioteca[j];
				Biblioteca[j] = temp;

			}
		}
	}
}

int *
conexion_1_svc(char *argp, struct svc_req *rqstp)
{
	static int result;

	if (IdAdmin != -1) {
		result = -1;
		return &result;
	}



	if (strcmp(argp, "563498") != 0) {
		result = -2;
		return &result;
	}

	srand(time(NULL));
	result =  1+rand()%RAND_MAX ;

	// printf("conexion establcindo...");

	IdAdmin = result;
	return &result;
}

bool_t *
desconexion_1_svc(int *argp, struct svc_req *rqstp)
{
	static bool_t result;

	if (IdAdmin != -1 && IdAdmin == *argp) {
		IdAdmin = -1;
		result = true;
		
	} else {
		result = false;
	}

	return &result;
}

int *
cargardatos_1_svc(TFichero *argp, struct svc_req *rqstp)
{
	static int result;

	if (IdAdmin == -1) {
		result = -1;
		return &result;
	}

	if (IdAdmin != argp->Ida) {
		result = -1;
		return &result;
	}



	FILE *fp = fopen(argp->NomFile, "rb");
	if (fp == NULL) {
		result = 0;
		return &result;
	}

	int Nleidos = 0;
	
	// si devuelve algo distinto de 1 es q falla la lectura
	if (fread(&Nleidos, sizeof(int), 1, fp) != 1) {
		fclose(fp);
		result = 0;
		return &result;
	}

	// si habia datos antes los borramos
	if (Biblioteca != NULL) {
		free(Biblioteca);
		Biblioteca = NULL;
	}

	NumLibros = 0;
	Tama = 0;

	
	// si hay libros reservamos memoria pa todos de golpe
	if (Nleidos > 0) 
	{
		Biblioteca = (TLibro *)malloc(Nleidos * sizeof(TLibro));
		
		if (Biblioteca == NULL) {
			fclose(fp);
			result = 0;
			NumLibros = 0;
			Tama = 0;
			return &result;
		}

		Tama = Nleidos;
		
		for (int i = 0; i < Nleidos; i++) {
			
			// si devuelve algo distinto de 1 es q falla la lectura
			int leido = fread(&Biblioteca[i], sizeof(TLibro), 1, fp);
			
			if (leido != 1) {
				break;
			}
			
			NumLibros++;
		}
	}

	fclose(fp);
	strcpy(NomFichero, argp->NomFile);
	
	OrdenarVector(CampoOrdenacion);
	result = 1;


	return &result;
}



bool_t *
guardardatos_1_svc(int *argp, struct svc_req *rqstp)
{
	static bool_t result;

	if (IdAdmin == -1) {
		result = false;
		return &result;
	}

	if (IdAdmin != *argp) {
		result = false;
		return &result;
	}

	if (strcmp(NomFichero, "") == 0) {
		result = false;
		return &result;
	}



	FILE *fp = fopen(NomFichero, "wb");
	if (fp == NULL) {
		result = false;
		return &result;
	}

	fwrite(&NumLibros, sizeof(int), 1, fp);

	//escribimos todos los libros d golpe en el fichero
	if (NumLibros > 0) {
		fwrite(Biblioteca, sizeof(TLibro), NumLibros, fp);
	}

	fclose(fp);
	result = true;

	//printf("guardando fichero...");

	return &result;
}

int *
nuevolibro_1_svc(TNuevo *argp, struct svc_req *rqstp)
{
	static int result;

	if (IdAdmin == -1) {
		result = -1;
		return &result;
	}

	if (IdAdmin != argp->Ida) {
		result = -1;
		return &result;
	}

	// miramos si ya existe el libro con ese isbn
	for (int i = 0; i < NumLibros; i++) {
		
		if (strcmp(Biblioteca[i].Isbn, argp->Libro.Isbn) == 0) {
			result = 0;
			return &result;
		}
	}

	/*
	 Biblioteca[NumLibros] = argp->Libro;
	 NumLibros++;
	 result=0;
	*/

	//miramos si nos hace falta memoria
	if (NumLibros >= Tama) {
		Tama = Tama + 4;
		Biblioteca = (TLibro *)realloc(Biblioteca, Tama * sizeof(TLibro));
	}

	Biblioteca[NumLibros] = argp->Libro;
	NumLibros++;

	OrdenarVector(CampoOrdenacion);
	result = 1;

	return &result;
}

int *
comprar_1_svc(TComRet *argp, struct svc_req *rqstp)
{
	static int result;

	if (IdAdmin == -1) {
		result = -1;
		return &result;
	}

	if (IdAdmin != argp->Ida) {
		result = -1;
		return &result;
	}

	for (int i = 0; i < NumLibros; i++) {
		if (strcmp(Biblioteca[i].Isbn, argp->Isbn) == 0) {
			Biblioteca[i].NoLibros = Biblioteca[i].NoLibros + argp->NoLibros;

			//si hay gente en espera les damos los libros
			//y ademas q haya libros disponibles

			printf("libros disponibles: %d", Biblioteca[i].NoLibros);
			
			if (Biblioteca[i].NoListaEspera > Biblioteca[i].NoLibros) {

				// hay mas gente esperando q libros damos todos los q hay
				Biblioteca[i].NoPrestados = Biblioteca[i].NoPrestados + Biblioteca[i].NoLibros;

				Biblioteca[i].NoListaEspera = Biblioteca[i].NoListaEspera - Biblioteca[i].NoLibros;
				Biblioteca[i].NoLibros = 0;

			} else {
				
				// hay libros de sobra damos uno a cada uno q espera
				Biblioteca[i].NoPrestados = Biblioteca[i].NoPrestados + Biblioteca[i].NoListaEspera;
				Biblioteca[i].NoLibros = Biblioteca[i].NoLibros - Biblioteca[i].NoListaEspera;

				Biblioteca[i].NoListaEspera = 0;
			}

			// aclaracion importante: se q se podria hacer con += o -= las asignaciones y es menos codigo
			// pero me parecia mas claro de leer asi la verdad y de hacerlo mas simple supongo q estaria bien
			// 

			OrdenarVector(CampoOrdenacion);
			result = 1;
			return &result;
		}
	}

	result = 0;
	return &result;
}

int *
retirar_1_svc(TComRet *argp, struct svc_req *rqstp)
{
	static int result;

	if (IdAdmin == -1) {
		result = -1;
		return &result;
	}

	if (IdAdmin != argp->Ida) {
		result = -1;
		return &result;
	}



	for (int i = 0; i < NumLibros; i++) {
		
		if (strcmp(Biblioteca[i].Isbn, argp->Isbn) == 0) {

			// comprobamos q hay suficientes
			if (Biblioteca[i].NoLibros < argp->NoLibros) {
				result = 2;
				return &result;
			}

			
			Biblioteca[i].NoLibros = Biblioteca[i].NoLibros - argp->NoLibros;
			
			OrdenarVector(CampoOrdenacion);
			result = 1;
			return &result;
		}
	}



	result = 0;
	return &result;
}

bool_t *
ordenar_1_svc(TOrdenacion *argp, struct svc_req *rqstp)
{
	static bool_t result;
	int campo;

	if (IdAdmin == -1) {
		result = false;
		return &result;
	}

	if (IdAdmin != argp->Ida) {
		result = false;
		return &result;
	}


	campo = argp->Campo;
	CampoOrdenacion = campo;
	OrdenarVector(campo);

	// printf("ordenando vector...");

	result = true;
	return &result;
}

int *
nlibros_1_svc(int *argp, struct svc_req *rqstp)
{
	static int result;

	result = NumLibros;
	return &result;
}



int *
buscar_1_svc(TConsulta *argp, struct svc_req *rqstp)
{
	static int result;



	if (IdAdmin == -1) {
		result = -2;
		return &result;
	}


	if (IdAdmin != argp->Ida) {
		result = -2;
		return &result;
	}

	for (int i = 0; i < NumLibros; i++) {
		
		if (strcmp(Biblioteca[i].Isbn, argp->Isbn) == 0) {

			result = i;
			return &result;
		}
	}

	// printf("buscando libro...");

	result = -1; 
	return &result;
}



TLibro *
descargar_1_svc(TPosicion *argp, struct svc_req *rqstp)
{
	static TLibro result;

	int pos = argp->Pos;

	if (pos < 0 || pos >= NumLibros) {

		// posicion fuera de rango
		strcpy(result.Isbn, "??");
		strcpy(result.Titulo, "??");
		strcpy(result.Autor, "??");
		result.Anio = 0;
		strcpy(result.Pais, "??");
		strcpy(result.Idioma, "??");
		result.NoLibros = 0;
		result.NoPrestados = 0;
		result.NoListaEspera = 0;

		return &result;
		
	}

	result = Biblioteca[pos];

	// si no es admin ocultamos algunos datos
	if (IdAdmin == -1 || IdAdmin != argp->Ida) {

		result.NoPrestados = 0;
		result.NoListaEspera = 0;
	}

	return &result;
}



int *
prestar_1_svc(TPosicion *argp, struct svc_req *rqstp)
{
	static int result;
	int pos = argp->Pos;

	if (pos < 0) {
		result = -1;
		return &result;
	}

	if (pos >= NumLibros) {
		result = -1;
		return &result;
	}

	/*
	 hay ejemplares?? si hay damos el prestado
	 si no ponemos en lista de espera
	*/

	if (Biblioteca[pos].NoLibros > 0) {

		Biblioteca[pos].NoLibros--;
		Biblioteca[pos].NoPrestados++;
		
		result = 1;
		
	} else {
		
		// no queda ninguno lista de espera
		Biblioteca[pos].NoListaEspera++;
		result = 0;
	}

	OrdenarVector(CampoOrdenacion);
	return &result;
}



int *
devolver_1_svc(TPosicion *argp, struct svc_req *rqstp)
{
	static int result;
	int pos;

	pos = argp->Pos;

	// comprobamos q la pos esta bien
	if (pos < 0) {
		result = -1;
		return &result;
	}

	if (pos >= NumLibros) {
		result = -1;
		return &result;
	}

	/*
	 Biblioteca[pos].NoPrestados--;
	 Biblioteca[pos].NoLibros++;
	 result = 1;
	*/

	if (Biblioteca[pos].NoListaEspera > 0) {
		// hay gente esperando

		Biblioteca[pos].NoListaEspera--;
		result = 0;

	} else {

		if (Biblioteca[pos].NoPrestados > 0) 
		{

			Biblioteca[pos].NoPrestados--;
			Biblioteca[pos].NoLibros++;
			result = 1;
		} else {
			// no se puede devolver
			result = 2;
		}
	}

	OrdenarVector(CampoOrdenacion);
	return &result;
}
