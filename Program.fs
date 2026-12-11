module Program

open System
open System.Windows.Forms
open Domain
open ContactPersistence
open ContactService

// =========================
// Validation Error Messages
// =========================

let errorText =
    function
    | EmptyName -> "Name cannot be empty."

    | InvalidName ->
        "Name must be 2-50 characters and contain only Arabic or English letters, spaces, hyphens, or apostrophes."

    | InvalidPhone -> "Enter a valid Egyptian mobile number: 11 digits starting with 010, 011, 012, or 015."

    | InvalidEmail -> "Please enter a valid email address."

    | DuplicatePhone -> "A contact with this phone number already exists."

let updateErrorText =
    function
    | ContactNotFound -> "The selected contact could not be found."

    | UpdateValidationError err -> errorText err

let deleteErrorText =
    function
    | DeleteContactNotFound -> "The selected contact could not be found."

// =========================
// Application Entry Point
// =========================

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()

    let book = ref (Map.empty: ContactBook)
    let selectedId = ref (None: int option)

    let form =
        new Form(
            Text = "Contact Management System",
            Width = 720,
            Height = 540,
            StartPosition = FormStartPosition.CenterScreen
        )

    // =========================
    // UI Helper Functions
    // =========================

    let label (parent: Control) (text: string) x y =
        new Label(Text = text, Left = x, Top = y + 4, Width = 60) |> parent.Controls.Add

    let textBox (parent: Control) x y w =
        let t = new TextBox(Left = x, Top = y, Width = w)
        parent.Controls.Add t
        t

    let button (parent: Control) (text: string) x y w =
        let b = new Button(Text = text, Left = x, Top = y, Width = w, Height = 26)
        parent.Controls.Add b
        b

    // =========================
    // Contact Form
    // =========================

    let group =
        new GroupBox(Text = "Add / Update contact", Left = 10, Top = 10, Width = 680, Height = 100)

    form.Controls.Add group

    label group "Name" 15 22
    let nameBox = textBox group 75 22 180

    label group "Phone" 270 22
    let phoneBox = textBox group 330 22 140

    label group "Email" 15 58
    let emailBox = textBox group 75 58 395

    let addBtn = button group "Add" 510 12 100
    let updateBtn = button group "Update" 510 42 100
    let deleteBtn = button group "Delete" 510 72 100

    // =========================
    // Search Section
    // =========================

    let searchGroup =
        new GroupBox(Text = "Search", Left = 10, Top = 120, Width = 680, Height = 60)

    form.Controls.Add searchGroup

    let searchBox = textBox searchGroup 15 22 250

    let searchBy =
        new ComboBox(Left = 280, Top = 22, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList)

    searchBy.Items.AddRange [| box "Name"; box "Phone" |]
    searchBy.SelectedIndex <- 0
    searchGroup.Controls.Add searchBy

    let searchBtn = button searchGroup "Search" 400 20 90
    let showAllBtn = button searchGroup "Show all" 500 20 90

    // =========================
    // Contacts Table
    // =========================

    let list =
        new ListView(
            Left = 10,
            Top = 195,
            Width = 680,
            Height = 290,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true
        )

    list.Columns.Add("ID", 50) |> ignore
    list.Columns.Add("Name", 200) |> ignore
    list.Columns.Add("Phone", 150) |> ignore
    list.Columns.Add("Email", 260) |> ignore

    form.Controls.Add list

    // =========================
    // Helper Functions
    // =========================

    let clearInputs () =
        nameBox.Clear()
        phoneBox.Clear()
        emailBox.Clear()
        selectedId.Value <- None

    let refresh (contacts: Contact list) =
        list.Items.Clear()

        for c in contacts do
            ListViewItem([| string c.Id; c.Name; c.Phone; c.Email |])
            |> list.Items.Add
            |> ignore

    let showValidationError message title =
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        |> ignore

    let applyBookChange (newBook: ContactBook) =
        book.Value <- newBook
        clearInputs ()
        refresh (allContacts newBook)

        match saveContacts newBook with
        | Ok() -> ()
        | Error err -> showValidationError $"Changes were applied, but could not be saved:\n{err}" "Save Error"

    // =========================
    // Select Contact
    // =========================

    list.SelectedIndexChanged.Add(fun _ ->
        if list.SelectedItems.Count > 0 then
            let item = list.SelectedItems.[0]

            match Int32.TryParse item.SubItems.[0].Text with
            | true, id ->
                selectedId.Value <- Some id
                nameBox.Text <- item.SubItems.[1].Text
                phoneBox.Text <- item.SubItems.[2].Text
                emailBox.Text <- item.SubItems.[3].Text

            | false, _ -> selectedId.Value <- None
        else
            selectedId.Value <- None)

    // =========================
    // Add Contact
    // =========================

    addBtn.Click.Add(fun _ ->
        match addContact book.Value nameBox.Text phoneBox.Text emailBox.Text with
        | Ok(newBook, _) ->
            applyBookChange newBook

            MessageBox.Show(
                "Contact added successfully.",
                "Add Contact",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
            |> ignore

        | Error e -> showValidationError (errorText e) "Cannot add contact")

    // =========================
    // Update Contact
    // =========================

    updateBtn.Click.Add(fun _ ->
        match selectedId.Value with
        | None -> showValidationError "Please select a contact from the list to update." "No contact selected"

        | Some id ->
            match updateContact book.Value id nameBox.Text phoneBox.Text emailBox.Text with
            | Ok(newBook, _) ->
                applyBookChange newBook

                MessageBox.Show(
                    "Contact updated successfully.",
                    "Update Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )
                |> ignore

            | Error e -> showValidationError (updateErrorText e) "Cannot update contact")

    // =========================
    // Delete Contact
    // =========================

    deleteBtn.Click.Add(fun _ ->
        match selectedId.Value with
        | None -> showValidationError "Please select a contact from the list to delete." "No contact selected"

        | Some id ->
            let answer =
                MessageBox.Show(
                    "Are you sure you want to delete this contact?",
                    "Confirm deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                )

            if answer = DialogResult.Yes then
                match deleteContact book.Value id with
                | Ok newBook ->
                    applyBookChange newBook

                    MessageBox.Show(
                        "Contact deleted successfully.",
                        "Delete Contact",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )
                    |> ignore

                | Error e -> showValidationError (deleteErrorText e) "Cannot delete contact")

    // =========================
    // Search Contacts
    // =========================

    searchBtn.Click.Add(fun _ ->
        let by = if searchBy.SelectedIndex = 0 then ByName else ByPhone

        let results = search by searchBox.Text book.Value

        refresh results

        if results.IsEmpty then
            MessageBox.Show("No contacts found.", "Search") |> ignore)

    // =========================
    // Show All Contacts
    // =========================

    showAllBtn.Click.Add(fun _ ->
        searchBox.Clear()
        refresh (allContacts book.Value))

    // =========================
    // Load Saved Contacts
    // =========================

    match loadContacts () with
    | Ok loadedBook ->
        book.Value <- loadedBook
        refresh (allContacts loadedBook)
    | Error err ->
        showValidationError $"Could not load saved contacts:\n{err}" "Load Error"

    // =========================
    // Run Application
    // =========================

    Application.Run form
    0
