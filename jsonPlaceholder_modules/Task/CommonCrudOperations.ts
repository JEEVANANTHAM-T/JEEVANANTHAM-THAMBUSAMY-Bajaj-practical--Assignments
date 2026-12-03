


export default interface CommonCrudOperations<T> {

    getAll(): T[];

    getDetailsById(id: number): T | undefined;

    insert(item: T): void;

      // Fetch data from JSONPlaceholder
    fetchAll(url: string,mapper: (data: any) => T): Promise<T[]>;

}
