const user1 = JSON.parse(sessionStorage.getItem("user"));

if (!user1) {
    alert("Please log in first")
    window.location.href = "home.html"
}
else {
    document.querySelector("#email").value = user1.email ?? ""
    document.querySelector("#firstname").value = user1.firstName ?? ""
    document.querySelector("#familyname").value = user1.lastName ?? ""

    document.querySelector("#welcome").textContent =
        `Hello ${user1.firstName ?? ""}, you succeeded login!`;
}

const updat = async () => {
    const updateUser = {
        email: document.querySelector("#email").value || user1.email,
        password: document.querySelector("#password").value || null,
        firstName: document.querySelector("#firstname").value || user1.firstName,
        lastName: document.querySelector("#familyname").value || user1.lastName
    }

    try {
        const response = await fetch(`api/Users/${user1.userId}`, {
            method: "PUT",
            headers: {
                'Content-Type': "application/json"
            },
            body: JSON.stringify(updateUser)
        })
        if (response.status === 401)
            throw new Error("Please log in again")
        if (!response.ok)
            throw new Error(await readError(response, "Updating your details failed"))

        sessionStorage.setItem("user", JSON.stringify(await response.json()));
        alert("Your details have been updated")
    }
    catch (error) {
        alert(error.message)
    }
}
