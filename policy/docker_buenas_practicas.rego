package main
import rego.v1

# Regla no dejar tag de imagen en "latest"
deny contains msg if {
    # Iteración con las instrucciones del dockerfile
    some instruction in instructions
    lower(instruction.Cmd) == "from" # Comparar el minúsculas
    imagen := lower(instruction.Value[0])
    endswith(imagen, ":latest")
    msg := sprintf("No se debe usar el tag latest en FROM: %v", [imagen])
}

# Regla dockerfile debe exponer puerto
deny contains msg if {
    not existe_expose
    msg := "El Dockerfile no expone ningún puerto (no tiene EXPOSE)"
}

existe_expose if {
    some instruction in instructions
    lower(instruction.Cmd) == "expose"
}

# Regla no ejecutarse como root
deny contains msg if {
    some instruction in instructions
    lower(instruction.Cmd) == "user"
    some usuario in instruction.Value
    split(lower(usuario), ":")[0] == "root"
    msg := "No se permite ejecutar el contenedor como root (USER root)"
}