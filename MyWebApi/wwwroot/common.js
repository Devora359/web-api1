// Turns a failed response into a message for the user.
const readError = async (response, defaultMessage) => {
    if (response.status === 409)
        return "This email is already registered"
    if (response.status === 400) {
        const problem = await response.json().catch(() => null)
        if (problem?.errors)
            return Object.values(problem.errors).map(messages => messages[0]).join("\n")
    }
    return defaultMessage
}

const logout = async () => {
    try {
        const response = await fetch("api/Users/logout", { method: "POST" })
        if (!response.ok)
            throw new Error("Logout failed")
        sessionStorage.removeItem("user")
        alert("You have logged out successfully")
        window.location.href = "home.html"
    }
    catch (e) {
        alert(e.message)
    }
}
