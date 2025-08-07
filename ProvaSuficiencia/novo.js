


function salvar(){

let itens = coletarItens()
if(itens == null){
    event.preventDefault();
    return 0
}

    fetch("https://localhost:7071/RestAPIFurb/Comandas", {
    method: "POST",
    headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer ' + localStorage.getItem("token")
    },
    body: JSON.stringify({
        idUsuario: Number(document.getElementById("id").value),
        nomeUsuario: document.getElementById("nome").value,
        telefoneUsuario: document.getElementById("telefone").value,
        itens: itens
    })
})
.then(res => res.status === 200 ? res.json() : res.text())
.then(res => {
    if (typeof res === "string") {
        alert(res); // Mensagem de erro (ex: 400 ou 500)
    } else if (res.error) {
        alert(res.error);
    } else {
        // Sucesso
        window.location.href = "itens.html";
    }
})
.catch(err => {
    alert("Erro ao enviar a comanda.");
    console.error(err);
});

}

function coletarItens() {
  const itensDiv = document.querySelector('.itens');
  const itens = [];

  itensDiv.querySelectorAll('.item').forEach(div => {
    const idProduto = div.querySelector('input[name="IdProduto[]"]').value;
    const nomeProduto = div.querySelector('input[name="NomeProduto[]"]').value;
    const preco = div.querySelector('input[name="Preco[]"]').value;

    if(!idProduto && (!nomeProduto || !preco)) {
        alert("Preencha todos os campos");
        return null;
    }

    itens.push({
      idProduto: idProduto,
      nome: nomeProduto,
      preco: parseFloat(preco) || 0
    });
  });

  return itens;
}