"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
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
        console.log("Post ID:", this.postId);
        console.log("Comment ID:", this.id);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
        console.log("Body:", this.body);
    }
}
exports.default = Commento;
//# sourceMappingURL=Commento.js.map