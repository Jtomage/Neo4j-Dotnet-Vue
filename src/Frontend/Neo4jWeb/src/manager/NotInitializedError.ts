export class NotInitializedError extends Error {
  constructor(message: string) {
    super(message)
    Object.setPrototypeOf(this, NotInitializedError.prototype)
    this.name = 'NotInitializedError'
  }
}
