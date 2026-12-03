"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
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
    // Generic method to fetch data using Fetch API
    async fetchAll(url, mapper) {
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error("Failed to fetch data");
        }
        const data = await response.json();
        return data.map((item) => mapper(item));
    }
}
exports.default = CommonRepository;
//# sourceMappingURL=CommonRepository.js.map