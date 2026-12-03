"use strict";
// ==========================================
// 1. CLASSES
// ==========================================
class Post {
    userId;
    id;
    title;
    body;
    constructor(userId, id, title, body) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.body = body;
    }
    display() {
        console.log("Post ID:", this.id);
        console.log("Title:", this.title);
        console.log("Body:", this.body);
    }
}
class Commento {
    postId;
    id;
    name;
    email;
    body;
    constructor(postId, id, name, email, body) {
        this.postId = postId;
        this.id = id;
        this.name = name;
        this.email = email;
        this.body = body;
    }
    display() {
        console.log("Comment ID:", this.id);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
    }
}
class Todo {
    userId;
    id;
    title;
    completed;
    constructor(userId, id, title, completed) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.completed = completed;
    }
    display() {
        console.log("Todo ID:", this.id);
        console.log("Title:", this.title);
        console.log("Completed:", this.completed);
    }
    markCompleted() {
        this.completed = true;
    }
}
class Geo {
    lat;
    lng;
    constructor(lat, lng) {
        this.lat = lat;
        this.lng = lng;
    }
}
class Address {
    street;
    suite;
    city;
    zipcode;
    geo;
    constructor(street, suite, city, zipcode, geo) {
        this.street = street;
        this.suite = suite;
        this.city = city;
        this.zipcode = zipcode;
        this.geo = geo;
    }
}
class Company {
    name;
    catchPhrase;
    bs;
    constructor(name, catchPhrase, bs) {
        this.name = name;
        this.catchPhrase = catchPhrase;
        this.bs = bs;
    }
}
class User {
    id;
    name;
    username;
    email;
    address;
    phone;
    website;
    company;
    constructor(id, name, username, email, address, phone, website, company) {
        this.id = id;
        this.name = name;
        this.username = username;
        this.email = email;
        this.address = address;
        this.phone = phone;
        this.website = website;
        this.company = company;
    }
    display() {
        console.log("User ID:", this.id);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
        console.log("City:", this.address.city);
        console.log("Company:", this.company.name);
    }
}
// ==========================================
// 3. IMPLEMENT GENERIC INTERFACE
// ==========================================
class CommonRepository {
    _db = [];
    getAll() {
        return this._db;
    }
    getDetailsById(id) {
        return this._db.find((item) => item.id === id);
    }
    insert(item) {
        this._db.push(item);
    }
}
// ==========================================
// 4. CREATE REPOSITORY INSTANCES
// ==========================================
const postcrud = new CommonRepository();
const commentcrud = new CommonRepository();
const todocrud = new CommonRepository();
const usercrud = new CommonRepository();
// ==========================================
// 5. GENERIC METHOD TO FETCH AND INSERT
// ==========================================
async function fetchAndInsert(url, repository, mapper) {
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }
    const data = await response.json();
    data.forEach((item) => {
        repository.insert(mapper(item));
    });
}
// ==========================================
// 6. FETCH, INSERT AND DISPLAY
// ==========================================
async function main() {
    // --------------------------------------
    // POSTS
    // --------------------------------------
    await fetchAndInsert("https://jsonplaceholder.typicode.com/posts", postcrud, data => new Post(data.userId, data.id, data.title, data.body));
    // --------------------------------------
    // COMMENTS
    // --------------------------------------
    await fetchAndInsert("https://jsonplaceholder.typicode.com/comments", commentcrud, data => new Commento(data.postId, data.id, data.name, data.email, data.body));
    // --------------------------------------
    // TODOS
    // --------------------------------------
    await fetchAndInsert("https://jsonplaceholder.typicode.com/todos", todocrud, data => new Todo(data.userId, data.id, data.title, data.completed));
    // --------------------------------------
    // USERS
    // --------------------------------------
    await fetchAndInsert("https://jsonplaceholder.typicode.com/users", usercrud, data => new User(data.id, data.name, data.username, data.email, new Address(data.address.street, data.address.suite, data.address.city, data.address.zipcode, new Geo(data.address.geo.lat, data.address.geo.lng)), data.phone, data.website, new Company(data.company.name, data.company.catchPhrase, data.company.bs)));
    // ======================================
    // 7. GET ALL AND GET BY ID
    // ======================================
    console.log("========== ALL POSTS ==========");
    console.log(postcrud.getAll());
    console.log("========== POST BY ID ==========");
    console.log(postcrud.getDetailsById(1));
    console.log("========== ALL COMMENTS ==========");
    console.log(commentcrud.getAll());
    console.log("========== COMMENT BY ID ==========");
    console.log(commentcrud.getDetailsById(1));
    console.log("========== ALL TODOS ==========");
    console.log(todocrud.getAll());
    console.log("========== TODO BY ID ==========");
    console.log(todocrud.getDetailsById(1));
    console.log("========== ALL USERS ==========");
    console.log(usercrud.getAll());
    console.log("========== USER BY ID ==========");
    console.log(usercrud.getDetailsById(1));
}
// ==========================================
// 8. EXECUTE MAIN
// ==========================================
main().catch(error => console.log(error));
//# sourceMappingURL=jsonPlaceholder.js.map