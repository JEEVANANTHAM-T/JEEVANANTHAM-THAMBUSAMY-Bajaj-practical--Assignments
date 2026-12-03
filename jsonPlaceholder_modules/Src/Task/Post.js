"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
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
        console.log("User ID:", this.userId);
        console.log("Post ID:", this.id);
        console.log("Title:", this.title);
        console.log("Body:", this.body);
    }
}
exports.default = Post;
//# sourceMappingURL=Post.js.map