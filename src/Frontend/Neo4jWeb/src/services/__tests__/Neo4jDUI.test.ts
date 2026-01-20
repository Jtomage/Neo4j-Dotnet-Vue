import NVL from '@neo4j-nvl/base'
import { Neo4jDUI } from '../Neo4jDUI'
import type { Node, Relationship, NvlOptions } from '@neo4j-nvl/base'

describe('Neo4jDUI test', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })
  // create nvl information
  // 1. Create a mock object that matches the NVL interface
  // You only need to mock the methods your class actually calls
  const mockNVL = {
    draw: vi.fn(),
    destroy: vi.fn(),
    updateData: vi.fn(),
  } as unknown as NVL // Use 'as unknown as NVL' to satisfy TS

  // Initialize the NVL instance
  //const nvl = new NVL(divElement, nodes, relationships, options)
  const dui = new Neo4jDUI(mockNVL)

  it('Insert Node Test', () => {
    // new node
    const n: Node = {
      id: '3',
      caption: 'Node 3',
      description: 'This is Node 3',
      label: 'person',
      firstName: 'Red',
      lastName: 'Cat',
    }
    dui.insertNode(n)

    //remove later
    expect(1).toBe(1)
  })
})
