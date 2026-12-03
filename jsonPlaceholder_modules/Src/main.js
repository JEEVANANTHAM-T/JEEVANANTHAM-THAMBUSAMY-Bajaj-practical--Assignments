"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Post_1 = __importDefault(require("./Task/Post"));
const Commento_1 = __importDefault(require("./Task/Commento"));
const Todo_1 = __importDefault(require("./Task/Todo"));
const User_1 = __importDefault(require("./Task/User"));
const Geo_1 = __importDefault(require("./Task/Geo"));
const Company_1 = __importDefault(require("./Task/Company"));
const Address_1 = __importDefault(require("./Task/Address"));
const CommonRepository_1 = __importDefault(require("./Task/CommonRepository"));
// ========================================
// 1. FETCH POSTS
// ========================================
async function getPosts() {
    const repository = new CommonRepository_1.default();
    try {
        const posts = await repository.fetchAll("https://jsonplaceholder.typicode.com/posts", (data) => new Post_1.default(data.userId, data.id, data.title, data.body));
        console.group("POST DETAILS");
        console.log("Total Posts:", posts.length);
        console.table(posts.slice(0, 10).map(post => ({
            UserID: post.userId,
            PostID: post.id,
            Title: post.title,
            Body: post.body
        })));
        console.groupEnd();
    }
    catch (error) {
        console.error("Post Error:", error);
    }
}
// ========================================
// 2. FETCH USERS
// ========================================
async function getUsers() {
    const repository = new CommonRepository_1.default();
    try {
        const users = await repository.fetchAll("https://jsonplaceholder.typicode.com/users", (data) => {
            const geo = new Geo_1.default(data.address.geo.lat, data.address.geo.lng);
            const address = new Address_1.default(data.address.street, data.address.suite, data.address.city, data.address.zipcode, geo);
            const company = new Company_1.default(data.company.name, data.company.catchPhrase, data.company.bs);
            return new User_1.default(data.id, data.name, data.username, data.email, address, data.phone, data.website, company);
        });
        console.group("USER DETAILS");
        console.log("Total Users:", users.length);
        console.table(users.map((user) => ({
            ID: user.id,
            Name: user.name,
            Username: user.username,
            Email: user.email,
            City: user.address.city,
            Company: user.company.name,
            Website: user.website
        })));
        console.groupEnd();
    }
    catch (error) {
        console.error("User Error:", error);
    }
}
// ========================================
// 3. FETCH TODOS
// ========================================
async function getTodos() {
    const repository = new CommonRepository_1.default();
    try {
        const todos = await repository.fetchAll("https://jsonplaceholder.typicode.com/todos", (data) => new Todo_1.default(data.userId, data.id, data.title, data.completed));
        console.group("TODO DETAILS");
        console.log("Total Todos:", todos.length);
        console.table(todos.slice(0, 10).map(todo => ({
            UserID: todo.userId,
            TodoID: todo.id,
            Title: todo.title,
            Completed: todo.completed
        })));
        console.groupEnd();
    }
    catch (error) {
        console.error("Todo Error:", error);
    }
}
// ========================================
// 4. FETCH COMMENTS
// ========================================
async function getComments() {
    const repository = new CommonRepository_1.default();
    try {
        const comments = await repository.fetchAll("https://jsonplaceholder.typicode.com/comments", (data) => new Commento_1.default(data.postId, data.id, data.name, data.email, data.body));
        console.group("COMMENT DETAILS");
        console.log("Total Comments:", comments.length);
        console.table(comments.slice(0, 10).map(comment => ({
            PostID: comment.postId,
            CommentID: comment.id,
            Name: comment.name,
            Email: comment.email,
            Body: comment.body
        })));
        console.groupEnd();
    }
    catch (error) {
        console.error("Comment Error:", error);
    }
}
// ========================================
// EXECUTE ALL FETCH OPERATIONS
// ========================================
async function main() {
    await Promise.all([
        getPosts(),
        getUsers(),
        getTodos(),
        getComments()
    ]);
    console.log("ALL API REQUESTS COMPLETED SUCCESSFULLY");
}
main();
//     // Create Post objects
// const post1 = new Post(
//     1,
//     101,
//     "Introduction to TypeScript",
//     "TypeScript is a strongly typed programming language."
// );
// const post2 = new Post(
//     2,
//     102,
//     "Introduction to Java",
//     "Java is an object-oriented programming language."
// );
// const postcrud: CommonCrudOperations<Post> =
//     new CommonRepository<Post>();
// // Insert Post objects
// postcrud.insert(post1);
// postcrud.insert(post2);
// // Display all posts
// console.log("========== POSTS ==========");
// console.log(postcrud.getAll());
// ///////////////////////////
// // Create Comment objects
// const comment1 = new Commento(
//     101,
//     1,
//     "Jeevanantham",
//     "jeeva@gmail.com",
//     "Very useful explanation."
// );
// const comment2 = new Commento(
//     102,
//     2,
//     "Jana",
//     "jana@gmail.com",
//     "Good explanation about Java."
// );
// const commentcrud: CommonCrudOperations<Commento> =
//     new CommonRepository<Commento>();
// // Insert Comment objects
// commentcrud.insert(comment1);
// commentcrud.insert(comment2);
// // Display all comments
// console.log("========== COMMENTS ==========");
// console.log(commentcrud.getAll());
// //////////////////////////////////////////////////////
// // Create Todo objects
// const todo1 = new Todo(
//     1,
//     101,
//     "Learn TypeScript",
//     false
// );
// const todo2 = new Todo(
//     2,
//     102,
//     "Learn Fetch API",
//     true
// );
// const todocrud: CommonCrudOperations<Todo> =
//     new CommonRepository<Todo>();
//     // Insert Todo objects
// todocrud.insert(todo1);
// todocrud.insert(todo2);
// // Display all todos
// console.log("========== TODOS ==========");
// console.log(todocrud.getAll());
// todocrud.getAll().forEach(todo => todo.display());
// ////////////////////////////////////////////////////////////////
// todo1.markCompleted();
// console.log("After completing todo:");
// todo1.display();
// // Create Geo objects
// const geo1 = new Geo("-37.3159", "81.1496");
// const geo2 = new Geo("-43.9509", "-34.4618");
// // Create Address objects
// const address1 = new Address(
//     "Kulas Light",
//     "Apt. 556",
//     "Gwenborough",
//     "92998-3874",
//     geo1
// );
// const address2 = new Address(
//     "Victor Plains",
//     "Suite 879",
//     "Wisokyburgh",
//     "90566-7771",
//     geo2
// );
// // Create Company objects
// const company1 = new Company(
//     "Romaguera-Crona",
//     "Multi-layered client-server neural-net",
//     "harness real-time e-markets"
// );
// const company2 = new Company(
//     "Deckow-Crist",
//     "Proactive didactic contingency",
//     "synergize scalable supply-chains"
// );
// // Create User objects
// const user1 = new User(
//     1,
//     "Leanne Graham",
//     "Bret",
//     "Sincere@april.biz",
//     address1,
//     "1-770-736-8031 x56442",
//     "hildegard.org",
//     company1
// );
// const user2 = new User(
//     2,
//     "Ervin Howell",
//     "Antonette",
//     "Shanna@melissa.tv",
//     address2,
//     "010-692-6593 x09125",
//     "anastasia.net",
//     company2
// );
// const usercrud: CommonCrudOperations<User> =
//     new CommonRepository<User>();
//     // Insert User objects
// usercrud.insert(user1);
// usercrud.insert(user2);
// // Display all users
// console.log("========== USERS ==========");
// console.log(usercrud.getAll());
//# sourceMappingURL=main.js.map