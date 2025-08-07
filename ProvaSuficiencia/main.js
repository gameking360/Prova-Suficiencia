


function enviar(evento){
    evento.preventDefault();
   let usuario = document.getElementById("usuario").value;
   let senha = document.getElementById("senha").value;

   fetch("https://localhost:7071/RestAPIFurb/Usuario/login", {
    method: "POST",
    headers: {
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({
        "usuario": usuario,
        "senha": senha
    })
}).then(res => res.json())
.then(res => {
    if(res.error) alert(res.error);
    else{
        localStorage.setItem("token", res.token);
        window.location.href = "itens.html";
    }
})

}