import type { NeoNode } from './NeoNode'
import type { NeoRelationship } from './NeoRelationships'

export interface NeoGraphElements {
  nodes?: NeoNode[]
  relationships?: NeoRelationship[]
}
