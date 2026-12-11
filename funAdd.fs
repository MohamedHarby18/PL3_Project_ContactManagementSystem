type Contact = {
    Name: string
    PhoneNumber: string
    Email: string
}

let addContact (name: string) (phoneNumber: string) (email: string) (contacts: Contact list) : Contact list =
    let newContact = {
        Name = name
        PhoneNumber = phoneNumber
        Email = email
    }
    newContact :: contacts