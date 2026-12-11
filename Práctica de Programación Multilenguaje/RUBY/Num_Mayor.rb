puts "Escribe un numero:"
numero = gets.to_i

mayor = numero

for i in 2..5

    puts "Escribe un numero:"
    numero = gets.to_i

    if numero > mayor
        mayor = numero
    end

end

puts "Numero mayor = #{mayor}"