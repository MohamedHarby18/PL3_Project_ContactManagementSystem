type Contact = {
    Name: string
    PhoneNumber: string
    Email: string
}

type ContactBook = Map<string, Contact>

let emptyBook: ContactBook = Map.empty

let addContact (name: string) (phoneNumber: string) (email: string) (contacts: ContactBook) : ContactBook =
    let newContact = {
        Name = name
        PhoneNumber = phoneNumber
        Email = email
    }
    Map.add email newContact contacts



