


const post = async () => {

    const email = document.querySelector("#email").value
    const password = document.querySelector("#password").value
    const firstname = document.querySelector("#firstname").value
    const familyname = document.querySelector("#familyname").value


    const user = {
        email: email, password: password, firstName: firstname, lastName: familyname
    };
    
    try {
        const response = await fetch("api/Users", {
           

            method: "POST",           
            headers: {
                'Content-Type': "application/json"
            },
            body: JSON.stringify(user)
        })
      


        if (!response.ok)
        {

            throw new Error(await readError(response, "Registration failed"));
        }
        else
        alert("You have registered successfully!")
    }
    catch (e) {
        alert(e.message);
    }

}



const login = async () => {

    const email = document.querySelector("#emaillog").value
    const password = document.querySelector("#passwordlog").value

    const userLogin = {
        email: email, password: password
    };

    try {
        const response = await fetch("api/Users/login", {


            method: "POST",
            headers: {
                'Content-Type': "application/json"
            },
            body: JSON.stringify(userLogin)
        })



        if (!response.ok) {

            throw new Error(response.status === 401 ? "Incorrect email or password" : await readError(response, "Login failed"));
        }
        else {

            const user = await response.json();
            sessionStorage.setItem("user",JSON.stringify(user))
            alert("You have logged in successfully!")



        }
           

    }
    catch (e) {
        alert(e.message);
    }

}




const strongPassword = async () => {

    const password = document.querySelector("#password").value
    try {
        const response = await fetch("api/password", {
            

            method: "POST",
            headers: {
                'Content-Type': "application/json"
            },
            body: JSON.stringify(password)
        })



        if (!response.ok) {

            throw new Error("error checking password");
        }
        else {
            alert("check your password...")

            const score = await response.json();
            document.querySelector("#passProgress").value = score;



        }
    }
        catch (e) {
            alert(e.message);
        }


}

