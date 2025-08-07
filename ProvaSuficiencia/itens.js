


function carregarItens(){
    fetch("https://localhost:7071/RestAPIFurb/Comandas", {
        method: "GET",
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem("token")
        }
    }).then(res => res.json())
    .then(res => {
        if(res.error) alert(res.error);
        else{
            let itens = document.querySelector(".conteudo .itens");
            itens.innerHTML = `<div class="item header">
            <div>Comanda</div>
            <div>Usuário</div>
            <div>Telefone</div>
            <div>Opções </div>
            </div>`;
            console.log(res);
            if(res.Status){
                alert(res.title);
            }
            else{
res.forEach(item => {
                let div = document.createElement("div");
                div.classList.add("item");
                
                div.innerHTML = `<div click="editar(${item.id})">${item.id}</div>
                                <div>${item.nomeUsuario}</div>
                                <div>${item.telefoneUsuario}</div>
                                <div><button onclick="excluir(${item.id})">Excluir</button></div>`;
                itens.appendChild(div);
            })
            }
            
        }
    })
}

function buscar(evento){
    evento.preventDefault();
    let id = document.getElementById("id").value;
    if(!id) carregarItens();
    else{
         fetch(`https://localhost:7071/RestAPIFurb/Comandas/${id}`, {
        method: "GET",
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem("token")
        }
    }).then(res =>  res.status === 200 ? res.json() : res.json())
    .then(res => {
        if(res.status == 404){
            alert(res.title);
            return 0;
        }

        if(res.error) alert(res.error);
        else{
            let itens = document.querySelector(".conteudo .itens");
            itens.innerHTML = `<div class="item header">
            <div>Comanda</div>
            <div>Usuário</div>
            <div>Telefone</div>
            <div>Opções </div>
            </div>
            
            <div>${res.id}</div>
                                <div>${res.nomeUsuario}</div>
                                <div>${res.telefoneUsuario}</div>
                                <div><button onclick="event.stopPropagation();excluir(${res.id})">Excluir</button></div>`;
        }
    })
    }
   
}

function editar(id){
    window.location.href = `editar.html`;
    localStorage.setItem("id", id);
}

function excluir(id){
    fetch(`https://localhost:7071/RestAPIFurb/Comandas/${id}`, {
        method: "DELETE",
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem("token")
        }
    }).then(res =>  res.status != 401 ? res.status : "Sem autorização")
    .then(res => {
        if(res == 200) alert("Comanda excluida com sucesso");
        if(typeof res === "string") alert(res);

        if(res.error) alert(res.error);
        else{
            window.location.href = "itens.html";
        }
    })
};




window.onload = carregarItens;