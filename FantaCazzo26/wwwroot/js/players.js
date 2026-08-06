document.addEventListener("DOMContentLoaded", function () {


    const searchInput = document.getElementById("playerSearch");

    const roleFilter = document.getElementById("roleFilter");

    const rows = document.querySelectorAll(".player-row");



    function filterPlayers()
    {

        const search = searchInput.value.toLowerCase();

        const role = roleFilter.value.toLowerCase();



        rows.forEach(row => {


            const text = row.innerText.toLowerCase();


            const playerRole = row.children[0]
                .innerText
                .toLowerCase();



            const matchText =
                text.includes(search);



            const matchRole =
                role === "" ||
                playerRole === role;



            if(matchText && matchRole)
            {
                row.style.display = "";
            }
            else
            {
                row.style.display = "none";
            }


        });

    }



    searchInput.addEventListener(
        "keyup",
        filterPlayers
    );


    roleFilter.addEventListener(
        "change",
        filterPlayers
    );


});