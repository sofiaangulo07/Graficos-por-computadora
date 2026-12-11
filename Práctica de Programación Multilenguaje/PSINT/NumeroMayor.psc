Algoritmo NumeroMayor
	
    Definir numero, mayor, i Como Entero
	
    Escribir "Escribe un numero:"
    Leer numero
	
    mayor = numero
	
    Para i = 2 Hasta 5 Hacer
		
        Escribir "Escribe un numero:"
        Leer numero
		
        Si numero > mayor Entonces
            mayor = numero
        FinSi
		
    FinPara
	
    Escribir "Numero mayor = ", mayor
	
FinAlgoritmo