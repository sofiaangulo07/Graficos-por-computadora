puts "Ingresa un numero:"
numero = gets.to_i

resultado = 0

for i in 1..numero

    if numero % i == 0
        resultado = resultado + 1
    end

end

if resultado == 2
    puts "#{numero} es primo"
else
    puts "#{numero} no es primo"
end