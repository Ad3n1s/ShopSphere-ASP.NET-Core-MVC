function ShowPage(id){
    document.querySelectorAll('[class^="page-"]').forEach(function(item) {
        if (item.classList.contains("page-"+id)){
            item.style.display = "flex";
        }
        else{
            item.style.display = "none";
        }
        
    })
}