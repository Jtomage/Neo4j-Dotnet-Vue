import type { Relationship } from '@neo4j-nvl/base'
import type { NeoNode } from './NeoNode'

export type NeoRelationship = Omit<Relationship, 'type'> & {
  type: string

  properties?: Record<string, unknown>
}

export const isRelationship = (entity: NeoNode | NeoRelationship): entity is NeoRelationship => {
  return 'type' in entity
}
