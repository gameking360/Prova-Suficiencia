

function buscarItem(){

    let id = localStorage.getItem("id");
    let url = `https://localhost:7071/RestAPIFurb/Comandas/${id}`;
    fetch(url, {
        method: "GET",
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem("token")
        }
    }).then(res => res.json())
    .then(res => {
        let itens = document.querySelector(".itens");
        let div = document.createElement("div");
        div.classList.add("item");
        let editItens = res.items
        editItens.forEach(edit => {
            let div = document.createElement("div");
            div.classList.add("item");
            div.innerHTML = `
                <div class="item">
                <div>
                <label for="IdProduto">Id</label>
                <input type="number" readonly value="${edit.id}" name="IdProduto[]" placeholder="Id do Produto" />
                </div>
                <div>
                <label for="NomeProduto">Nome</label>
                <input type="text" value="${edit.nome}" name="NomeProduto[]" placeholder="Nome Produto" />
                </div>
                <div>
                <label for="Preco">Preco</label>
                <input type="number" value="${edit.preco}" name="Preco[]" step="0.01" min="0" placeholder="0.00" />
                </div>
                </div>
            `;
            itens.appendChild(div);
        })
    })
}


function editar(id){

    let itens = coletarItens();

    fetch(`https://localhost:7071/RestAPIFurb/Comandas/${id}`, {
        method: "PUT",
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem("token")
        },
        body: JSON.stringify(itens)}).then(res => res.ok ? res.text() : res.text())
        .then(res => {
            alert(res);
            window.location.href = "itens.html";
        })
}

function coletarItens() {
  const itensDiv = document.querySelector('.itens');
  const itens = [];


  itensDiv.querySelectorAll('.item').forEach(div => {
    console.log(div);
    const idProduto = div.querySelector('input[name="IdProduto[]"]').value;
    const nomeProduto = div.querySelector('input[name="NomeProduto[]"]').value;
    const preco = div.querySelector('input[name="Preco[]"]').value;

   

    itens.push({
      id: idProduto,
      nome: nomeProduto,
      preco: parseFloat(preco) || 0
    });
  });

  return itens;
}

window.addEventListener("load", buscarItem);