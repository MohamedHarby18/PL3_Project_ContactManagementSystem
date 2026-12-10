module Program

open System
open System.Windows.Forms
open Domain
open ContactService

let errorText =
    function
    | EmptyName -> "Name cannot be empty."
    | InvalidPhone -> "Phone must be 7-15 digits (an optional leading + is allowed)."
    | InvalidEmail -> "Please enter a valid email, e.g. name@example.com."
    | DuplicatePhone -> "A contact with this phone number already exists."

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()

    let book = ref (Map.empty: ContactBook)

    let form =
        new Form(Text = "Contact Management System", Width = 720, Height = 540,
                 StartPosition = FormStartPosition.CenterScreen)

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

    let group = new GroupBox(Text = "Add new contact", Left = 10, Top = 10, Width = 680, Height = 100)
    form.Controls.Add group
    label group "Name" 15 22
    let nameBox = textBox group 75 22 180
    label group "Phone" 270 22
    let phoneBox = textBox group 330 22 140
    label group "Email" 15 58
    let emailBox = textBox group 75 58 395
    let addBtn = button group "Add" 510 40 100

    let searchGroup = new GroupBox(Text = "Search", Left = 10, Top = 120, Width = 680, Height = 60)
    form.Controls.Add searchGroup
    let searchBox = textBox searchGroup 15 22 250
    let searchBy = new ComboBox(Left = 280, Top = 22, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList)
    searchBy.Items.AddRange [| box "Name"; box "Phone" |]
    searchBy.SelectedIndex <- 0
    searchGroup.Controls.Add searchBy
    let searchBtn = button searchGroup "Search" 400 20 90
    let showAllBtn = button searchGroup "Show all" 500 20 90

    let list =
        new ListView(Left = 10, Top = 195, Width = 680, Height = 290,
                     View = View.Details, FullRowSelect = true, GridLines = true)
    list.Columns.Add("ID", 50) |> ignore
    list.Columns.Add("Name", 200) |> ignore
    list.Columns.Add("Phone", 150) |> ignore
    list.Columns.Add("Email", 260) |> ignore
    form.Controls.Add list

    let refresh (contacts: Contact list) =
        list.Items.Clear()
        for c in contacts do
            ListViewItem([| string c.Id; c.Name; c.Phone; c.Email |]) |> list.Items.Add |> ignore

    addBtn.Click.Add(fun _ ->
        match addContact book.Value nameBox.Text phoneBox.Text emailBox.Text with
        | Ok(newBook, _) ->
            book.Value <- newBook
            nameBox.Clear(); phoneBox.Clear(); emailBox.Clear()
            refresh (allContacts newBook)
        | Error e ->
            MessageBox.Show(errorText e, "Cannot add contact", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            |> ignore)

    searchBtn.Click.Add(fun _ ->
        let by = if searchBy.SelectedIndex = 0 then ByName else ByPhone
        let results = search by searchBox.Text book.Value
        refresh results
        if results.IsEmpty then
            MessageBox.Show("No contacts found.", "Search") |> ignore)

    showAllBtn.Click.Add(fun _ ->
        searchBox.Clear()
        refresh (allContacts book.Value))

    Application.Run form
    0