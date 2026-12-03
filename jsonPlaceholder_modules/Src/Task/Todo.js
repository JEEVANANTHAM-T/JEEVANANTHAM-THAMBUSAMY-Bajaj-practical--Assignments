"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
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
        console.log("User ID:", this.userId);
        console.log("Todo ID:", this.id);
        console.log("Title:", this.title);
        console.log("Completed:", this.completed);
    }
    markCompleted() {
        this.completed = true;
    }
}
exports.default = Todo;
//# sourceMappingURL=Todo.js.map