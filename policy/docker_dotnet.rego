package main
import rego.v1

# Preparación del set de instrucciones
instructions contains instruction if {
    walk(input, [_, instruction])
    is_object(instruction)
    instruction.Cmd
}

# Regla para uso de multistage
deny contains msg if {
    not es_multistage
    msg := "Dockerfile no usa multistage para build (no hay varios FROM)"
}
# Regla auxiliar
es_multistage if {
    # Función count + iteracción con comparación
    from_count := count([instruction |
        some instruction in instructions
        lower(instruction.Cmd) == "from"
    ])
    from_count >= 2
}

# Regla para puertos expuestos
deny contains msg if {
    some instruction in instructions
    lower(instruction.Cmd) == "expose"
    some puerto in instruction.Value
    not puerto_valido(puerto)
    msg := sprintf("El puerto %v no es válido, solo se permiten 7070 y 7071", [puerto])
}

puerto_valido(p) if { p == "8080" }

# Regla para denegar recursos .NET diferentes de la versión 10
deny contains msg if {
    some instruction in instructions
    lower(instruction.Cmd) == "from"
    not contains(lower(instruction.Value[0]), sprintf(":10", [version]))
    msg := sprintf("No se permite usar recursos diferentes de la versión 10: %v", [lower(instruction.Value[0])])
}