///<summary>
///ListNode class with prev and next values
///</summary>
public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode prev;
    public ListNode(int value, ListNode next = null, ListNode prev = null)
    {
        this.val = value;
        this.next = next;
        this.prev = prev;
    }
}

/**
 * Your MyLinkedList object will be instantiated and called as such:
 * MyLinkedList obj = new MyLinkedList();
 * int param_1 = obj.Get(index);
 * obj.AddAtHead(val);
 * obj.AddAtTail(val);
 * obj.AddAtIndex(index,val);
 * obj.DeleteAtIndex(index);
 */
public class MyLinkedList
{
    private ListNode head;
    private ListNode tail;
    private int lnkSize;

    public int Count => lnkSize;

    //MyLinkedList() Initializes the MyLinkedList object.
    public MyLinkedList()
    {
        //dummy values
        this.head = new ListNode(-1, null, null);
        this.tail = new ListNode(-2, null, this.head);
        this.head.next = tail;
    }

    //int get(int index) Get the value of the index-th node in the linked list.If the index is invalid, return -1.
    public int Get(int index)
    {
        //target index out of the scope
        if (index < 0 || index >= lnkSize)
        {
            return -1;
        }

        ListNode curr = this.head.next;

        for (int i = 0; i < index; i++)
        {
            curr = curr.next;
        }

        return curr.val;
    }

    //void addAtHead(int val) Add a node of value val before the first element of the linked list. After the insertion,
    //the new node will be the first node of the linked list.
    public void AddAtHead(int val)
    {
        //create a new node
        ListNode newNode = new ListNode(
            val,
            this.head.next,
            this.head);

        //reconnect the head's nodes
        this.head.next.prev = newNode;
        this.head.next = newNode;

        lnkSize++;
    }

    //void addAtTail(int val) Append a node of value val as the last element of the linked list.
    public void AddAtTail(int val)
    {
        ListNode newNode = new ListNode(
            val,
            this.tail,
            this.tail.prev
            );

        //reconnect the tail's nodes
        this.tail.prev.next = newNode;
        this.tail.prev = newNode;

        lnkSize++;
    }

    //void addAtIndex(int index, int val) Add a node of value val before the index - th node in the linked list.If index equals the length of the
    //linked list, the node will be appended to the end of the linked list.If index is greater than the length, the node will not be inserted.
    public void AddAtIndex(int index, int val)
    {
        //target index out of the scope
        if (index < 0 || index > lnkSize)
        {
            return; //skip
        }
        else if (index == lnkSize)
        {
            AddAtTail(val);
        }
        else
        {
            ListNode oldNode = this.head.next;

            for (int i = 0; i < index; i++)
            {
                oldNode = oldNode.next;
            }

            //create a new node
            ListNode newNode = new ListNode(
                val,
                oldNode,
                oldNode.prev
                );

            //reconnect the head's nodes
            oldNode.prev.next = newNode;
            oldNode.prev = newNode;

            lnkSize++;
        }
    }

    //void deleteAtIndex(int index) Delete the index - th node in the linked list, if the index is valid.
    public void DeleteAtIndex(int index)
    {
        //target index out of the scope
        if (index < 0 || index >= lnkSize)
        {
            return; //skip
        }
        else
        {
            //get the target index
            ListNode targetNode = this.head.next;

            for (int i = 0; i < index; i++)
            {
                targetNode = targetNode.next;
            }

            //update links
            targetNode.next.prev = targetNode.prev;
            targetNode.prev.next = targetNode.next;
            
            //decrease size
            lnkSize--;
        }
    }
}