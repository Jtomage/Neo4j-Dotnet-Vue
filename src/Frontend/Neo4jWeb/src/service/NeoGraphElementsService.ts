import type { InjectionKey } from 'vue'
import { ApiService } from './ApiService'
import type { NeoGraphElements, NeoNode, NeoRelationship } from '@/models'

export class NeoGraphElementsService extends ApiService {
  async getAll(): Promise<NeoGraphElements> {
    return this.get<NeoGraphElements>('/all')
  }

  async addNode(node: NeoNode): Promise<boolean> {
    return this.post<boolean, NeoNode>('/node/add', node)
  }

  async addRelationship(relationships: NeoRelationship): Promise<boolean> {
    return this.post<boolean, NeoRelationship>('/relationship/add', relationships)
  }

  async updateNode(node: NeoNode): Promise<boolean> {
    return this.put<boolean, NeoNode>(`/node/update/${node.id}`, node)
  }

  async updateRelationship(relationship: NeoRelationship): Promise<boolean> {
    return this.put<boolean, NeoRelationship>(
      `/relationship/update/${relationship.id}`,
      relationship,
    )
  }

  async deleteNode(node: NeoNode): Promise<boolean> {
    return this.delete<boolean>(`/node/delete/${node.id}`)
  }

  async deleteRelationship(relationship: NeoRelationship): Promise<boolean> {
    return this.delete<boolean>(`/relationship/delete/${relationship.id}`)
  }
}

export const NeoGraphElementsServiceKey: InjectionKey<NeoGraphElementsService> = Symbol(
  'NeoGraphElementsServices',
)
